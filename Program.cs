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
        var app = new Application();
        var window = new Window { Title = "ParallelRace v0.1.0 – Testversion", Width = 1100, Height = 720, MinWidth = 800, MinHeight = 500, Background = B("#10151E"), Foreground = Brushes.White, WindowStartupLocation = WindowStartupLocation.CenterScreen };
        var root = new DockPanel();
        var menu = new StackPanel { Width = 210, Background = B("#171F2B") };
        DockPanel.SetDock(menu, Dock.Left);
        root.Children.Add(menu);
        var body = new StackPanel { Margin = new Thickness(30) };
        root.Children.Add(new ScrollViewer { Content = body });
        TextBlock Text(string s, double size) => new() { Text = s, FontSize = size, Foreground = Brushes.White, Margin = new Thickness(0, 0, 0, 14), TextWrapping = TextWrapping.Wrap };
        menu.Children.Add(new TextBlock { Text = "PARALLEL RACE", FontSize = 20, FontWeight = FontWeights.Bold, Foreground = B("#8FC5FF"), Margin = new Thickness(15, 25, 10, 25) });
        void Show(string page)
        {
            body.Children.Clear();
            body.Children.Add(Text(page, 30));
            body.Children.Add(Text("Demo-Veranstaltung · Testdaten · Keine Rennberechnung", 15));
            if (page == "Übersicht")
            {
                var cards = new WrapPanel();
                foreach (var item in new[] { "20 Starter", "3 aktive Gruppen", "5 Klassen", "3 Laufphasen" })
                    cards.Children.Add(new Border { Background = B("#202B3B"), CornerRadius = new CornerRadius(8), Padding = new Thickness(22), Margin = new Thickness(0, 0, 12, 12), Child = Text(item, 22) });
                body.Children.Add(cards);
                foreach (var item in new[] { "Gruppe A – K1 / K2 – 3 Starter", "Gruppe B – K3 / K4 – 10 Starter", "Gruppe C – K5 – 7 Starter", "Gruppe D – nicht belegt" })
                    body.Children.Add(new Border { Background = B("#202B3B"), Padding = new Thickness(15), Margin = new Thickness(0, 0, 0, 8), CornerRadius = new CornerRadius(5), Child = Text(item, 18) });
            }
            else if (page == "Teilnehmer")
            {
                var grid = new DataGrid { AutoGenerateColumns = true, IsReadOnly = true, ItemsSource = Enumerable.Range(1, 5).Select(i => new { Startnummer = i, Fahrer = $"Testfahrer {i}", Klasse = $"K{i}" }).ToList() };
                body.Children.Add(grid);
            }
            else body.Children.Add(Text("Dieser Bereich ist für die nächste Entwicklungsphase vorbereitet.", 18));
        }
        foreach (var page in new[] { "Übersicht", "Veranstaltung", "Teilnehmer", "Losungsläufe", "Halbfinale", "Finale", "Ergebnisse", "Mannschaften", "Drucken" })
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
