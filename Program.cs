using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ParallelRace;
public static class Program
{
    static Brush B(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;
    [STAThread]
    public static void Main()
    {
        using var store = new RaceStore();
        var app = new Application();
        var window = new Window { Title = "ParallelRace v0.6.0 – Testversion", Width = 1100, Height = 720, MinWidth = 800, MinHeight = 500, Background = B("#10151E"), Foreground = Brushes.White, WindowStartupLocation = WindowStartupLocation.CenterScreen };
        var root = new DockPanel();
        var menu = new StackPanel { Width = 210, Background = B("#171F2B") };
        DockPanel.SetDock(menu, Dock.Left);
        var menuScroll = new ScrollViewer { Content = menu, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; DockPanel.SetDock(menuScroll, Dock.Left); root.Children.Add(menuScroll);
        var body = new StackPanel { Margin = new Thickness(30) };
        root.Children.Add(new ScrollViewer { Content = body });
        menu.Children.Add(new TextBlock { Text = "PARALLEL RACE", FontSize = 20, FontWeight = FontWeights.Bold, Foreground = B("#8FC5FF"), Margin = new Thickness(15, 25, 10, 25) });
        var pages = new RacePages(store, body);
        void Show(string page) => pages.Show(page);
        foreach (var page in new[] { "Übersicht", "Veranstaltung", "Parameter", "Teilnehmer", "Fahrerklassen", "Losungsläufe", "Halbfinale", "Finale", "Ergebnisse", "Mannschaften", "Kontrolle", "Drucken", "Listendesigner", "Zeitwertung", "Historie", "Archiv", "Originalergebnisse", "Vereinslogos", "Live-Anzeige" })
        {
            var button = new Button { Content = page, FontSize = 16, Foreground = Brushes.White, Background = B("#304766"), BorderThickness = new Thickness(0), Padding = new Thickness(12), Margin = new Thickness(10, 3, 10, 3), HorizontalContentAlignment = HorizontalAlignment.Left };
            button.Click += (_, _) => Show(page);
            menu.Children.Add(button);
        }
        window.Content = root;
        Show("Übersicht");
        app.Run(window);
    }
}
