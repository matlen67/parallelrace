using Microsoft.Data.Sqlite;
using System.IO;
using System.Data;
namespace ParallelRace;
public sealed class RaceStore : IDisposable {
 SqliteConnection db = null!;
 public string ActivePath {get;private set;} = "";
 readonly string dir;
 public RaceStore() {
 dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ParallelRace");
 Directory.CreateDirectory(dir);
 var pending=Path.Combine(dir,"pending.db");if(File.Exists(pending))File.Move(pending,Path.Combine(dir,"race.db"),true);
 var last=Path.Combine(dir,"active.txt");var path=File.Exists(last)?File.ReadAllText(last):Path.Combine(dir,"race.db");Open(File.Exists(path)?path:Path.Combine(dir,"race.db"));
 }
 void Open(string path){db=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,ForeignKeys=true,Pooling=false}.ToString());db.Open();ActivePath=path;
 Run("CREATE TABLE IF NOT EXISTS classes(id INTEGER PRIMARY KEY,name TEXT NOT NULL UNIQUE); CREATE TABLE IF NOT EXISTS drivers(id INTEGER PRIMARY KEY,number TEXT NOT NULL UNIQUE,first TEXT NOT NULL,last TEXT NOT NULL,class_id INTEGER NOT NULL REFERENCES classes(id)); CREATE TABLE IF NOT EXISTS times(id INTEGER PRIMARY KEY,driver_id INTEGER NOT NULL REFERENCES drivers(id),phase TEXT NOT NULL,t1 INTEGER,t2 INTEGER,p1 INTEGER NOT NULL,p2 INTEGER NOT NULL);");
 Run("CREATE TABLE IF NOT EXISTS settings(key TEXT PRIMARY KEY,value TEXT NOT NULL);");
 if(Read("SELECT key FROM settings WHERE key='classes_initialized'").Count==0){
 for(int i=1;i<=5;i++)Run("INSERT OR IGNORE INTO classes(name) SELECT $p0 WHERE NOT EXISTS(SELECT 1 FROM classes WHERE name=$p1)", "K"+i,"Klasse "+i);
 Run("INSERT INTO settings(key,value) VALUES('classes_initialized','1')");
 }
 Run("CREATE TABLE IF NOT EXISTS driver_details(driver_id INTEGER PRIMARY KEY REFERENCES drivers(id) ON DELETE CASCADE,vehicle TEXT NOT NULL,capacity TEXT NOT NULL,birth TEXT NOT NULL,status TEXT NOT NULL); CREATE TABLE IF NOT EXISTS driver_teams(driver_id INTEGER PRIMARY KEY REFERENCES drivers(id) ON DELETE CASCADE,team TEXT NOT NULL); CREATE TABLE IF NOT EXISTS audit(id INTEGER PRIMARY KEY,stamp TEXT NOT NULL,entity TEXT NOT NULL,action TEXT NOT NULL,record_id INTEGER,old_value TEXT,new_value TEXT);");
 foreach(var (table,cols,key) in new[]{("drivers","number,first,last,class_id","id"),("times","driver_id,phase,t1,t2,p1,p2","id"),("classes","name","id"),("driver_details","vehicle,capacity,birth,status","driver_id"),("driver_teams","team","driver_id")}){
 string Json(string prefix)=>"json_array("+string.Join(",",cols.Split(',').Select(c=>prefix+"."+c))+")";
 foreach(var action in new[]{"INSERT","UPDATE","DELETE"})Run("CREATE TRIGGER IF NOT EXISTS audit_"+table+"_"+action+" AFTER "+action+" ON "+table+" BEGIN INSERT INTO audit(stamp,entity,action,record_id,old_value,new_value) VALUES(datetime('now','localtime'),'"+table+"','"+action+"',"+(action=="DELETE"?"OLD.":"NEW.")+key+","+(action=="INSERT"?"NULL":Json("OLD"))+","+(action=="DELETE"?"NULL":Json("NEW"))+"); END;");
 }
 }
 public string[] Events()=>Directory.GetFiles(dir,"event-*.db").Concat(new[]{Path.Combine(dir,"race.db")}).Where(File.Exists).OrderBy(x=>x).ToArray();
 public void SelectEvent(string path){if(path==ActivePath)return;db.Dispose();Open(path);File.WriteAllText(Path.Combine(dir,"active.txt"),path);}
 public void ImportEvent(string path){using var source=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly,Pooling=false}.ToString());source.Open();using var c=source.CreateCommand();c.CommandText="SELECT count(*) FROM sqlite_master WHERE type='table' AND name IN ('drivers','classes','times','settings')";if(Convert.ToInt32(c.ExecuteScalar())!=4)throw new IOException("Keine gültige ParallelRace-Datenbank.");c.CommandText="SELECT value FROM settings WHERE key='event_date'";var date=Convert.ToString(c.ExecuteScalar());if(!DateTime.TryParse(date,out var d))throw new IOException("Veranstaltungsdatum fehlt.");var dest=Path.Combine(dir,"event-"+d.ToString("yyyy-MM-dd")+".db");if(File.Exists(dest))throw new IOException("Dieses Datum existiert bereits. Vorhandene Daten werden nicht überschrieben.");using(var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=dest,Pooling=false}.ToString())){target.Open();source.BackupDatabase(target);}SelectEvent(dest);}
 public void CreateEvent(DateTime date){var path=Path.Combine(dir,"event-"+date.ToString("yyyy-MM-dd")+".db");if(File.Exists(path))throw new IOException("Datum existiert bereits.");SelectEvent(path);Run("INSERT INTO settings VALUES('event_date',$p0),('event_organizer','AC Kellinghusen')",date.ToString("yyyy-MM-dd"));}
 string AutoPath()=>Path.Combine(dir,"Archiv-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".db");
 public void Backup(string path){if(File.Exists(path))throw new IOException("Bitte einen neuen Dateinamen wählen.");using var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path}.ToString());target.Open();db.BackupDatabase(target);}
 public void QueueRestore(string path){using var source=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly}.ToString());source.Open();using var check=source.CreateCommand();check.CommandText="SELECT count(*) FROM sqlite_master WHERE type='table' AND name IN ('drivers','classes','times','settings')";if(Convert.ToInt32(check.ExecuteScalar())!=4)throw new IOException("Keine gültige ParallelRace-Datenbank.");Backup(AutoPath());var pending=Path.Combine(dir,"pending.db");if(File.Exists(pending))throw new IOException("Ein Archivwechsel ist bereits vorgemerkt.");using var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=pending}.ToString());target.Open();source.BackupDatabase(target);}
 public void NewEvent(){Backup(AutoPath());Run("BEGIN; DELETE FROM times; DELETE FROM audit; DELETE FROM settings WHERE key LIKE 'event_%'; UPDATE driver_details SET status='Angemeldet'; COMMIT;");}
 public void Run(string sql,params object?[] values){using var c=Command(sql,values);c.ExecuteNonQuery();}
 SqliteCommand Command(string sql,object?[] values){var c=db.CreateCommand();c.CommandText=sql;for(int i=0;i<values.Length;i++)c.Parameters.AddWithValue("$p"+i,values[i]??DBNull.Value);return c;}
 public DataView Read(string sql){using var c=Command(sql,Array.Empty<object>());using var r=c.ExecuteReader();var t=new DataTable();t.Load(r);return t.DefaultView;}
 public void Dispose()=>db.Dispose();
}