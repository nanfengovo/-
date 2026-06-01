using Avalonia.Controls;
using Avalonia.Interactivity;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
                await vm.LoadAllAsync();
        };
    }

    private void Navigate(string viewName)
    {
        if (DataContext is MainWindowViewModel vm)
            vm.NavigateTo(viewName);
    }

    private void OnDashboardClick(object? sender, RoutedEventArgs e) => Navigate("Dashboard");
    private void OnArticlesClick(object? sender, RoutedEventArgs e) => Navigate("Articles");
    private void OnStocksClick(object? sender, RoutedEventArgs e) => Navigate("Stocks");
    private void OnTradesClick(object? sender, RoutedEventArgs e) => Navigate("Trades");
    private void OnInsightsClick(object? sender, RoutedEventArgs e) => Navigate("Insights");
    private void OnNotesClick(object? sender, RoutedEventArgs e) => Navigate("Notes");
}
