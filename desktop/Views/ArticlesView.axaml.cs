using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class ArticlesView : UserControl
{
    public ArticlesView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is ArticlesViewModel vm)
                await vm.LoadAsync();
        };
    }
}
