using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class TradesViewModel : ViewModelBase
{
    private readonly ApiService _api;

    public ObservableCollection<Trade> Trades { get; } = new();

    public TradesViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var trades = await _api.GetTradesAsync();
        Trades.Clear();
        foreach (var t in trades)
            Trades.Add(t);
    }
}
