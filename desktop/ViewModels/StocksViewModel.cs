using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class StocksViewModel : ViewModelBase
{
    private readonly ApiService _api;

    public ObservableCollection<Stock> Stocks { get; } = new();

    public StocksViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var stocks = await _api.GetStocksAsync();
        Stocks.Clear();
        foreach (var s in stocks)
            Stocks.Add(s);
    }
}
