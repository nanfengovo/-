using Avalonia.Controls;
using StockBrain.Desktop.ViewModels;

namespace StockBrain.Desktop.Views;

public partial class NotesView : UserControl
{
    public NotesView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is NotesViewModel vm)
                await vm.LoadAsync();
        };
    }
}
