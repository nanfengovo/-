using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is DashboardViewModel vm)
                await vm.LoadAsync();
        };
    }
}
