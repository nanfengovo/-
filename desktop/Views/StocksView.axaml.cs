using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class StocksView : UserControl
{
    public StocksView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is StocksViewModel vm)
                await vm.LoadAsync();
        };
    }
}
