using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class TradesView : UserControl
{
    public TradesView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is TradesViewModel vm)
                await vm.LoadAsync();
        };
    }
}
