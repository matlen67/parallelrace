using Microsoft.Data.Sqlite;
using System.IO;
using System.Data;
namespace ParallelRace;
public sealed class RaceStore : IDisposable {
 readonly SqliteConnection db;
 public RaceStore() {
 var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ParallelRace");
 Directory.CreateDirectory(dir);
 db=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=Path.Combine(dir,"race.db"),ForeignKeys=true}.ToString()); db.Open();
 Run("CREATE TABLE IF NOT EXISTS classes(id INTEGER PRIMARY KEY,name TEXT NOT NULL UNIQUE); CREATE TABLE IF NOT EXISTS drivers(id INTEGER PRIMARY KEY,number TEXT NOT NULL UNIQUE,first TEXT NOT NULL,last TEXT NOT NULL,class_id INTEGER NOT NULL REFERENCES classes(id)); CREATE TABLE IF NOT EXISTS times(id INTEGER PRIMARY KEY,driver_id INTEGER NOT NULL REFERENCES drivers(id),phase TEXT NOT NULL,t1 INTEGER,t2 INTEGER,p1 INTEGER NOT NULL,p2 INTEGER NOT NULL);");
 }
 public void Run(string sql,params object?[] values){using var c=Command(sql,values);c.ExecuteNonQuery();}
 SqliteCommand Command(string sql,object?[] values){var c=db.CreateCommand();c.CommandText=sql;for(int i=0;i<values.Length;i++)c.Parameters.AddWithValue("$p"+i,values[i]??DBNull.Value);return c;}
 public DataView Read(string sql){using var c=Command(sql,Array.Empty<object>());using var r=c.ExecuteReader();var t=new DataTable();t.Load(r);return t.DefaultView;}
 public void Dispose()=>db.Dispose();
}