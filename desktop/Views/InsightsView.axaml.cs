using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class InsightsView : UserControl
{
    public InsightsView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is InsightsViewModel vm)
                await vm.LoadAsync();
        };
    }
}
