using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class InsightsViewModel : ViewModelBase
{
    private readonly ApiService _api;

    public ObservableCollection<Insight> Insights { get; } = new();

    public InsightsViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var insights = await _api.GetInsightsAsync();
        Insights.Clear();
        foreach (var i in insights)
            Insights.Add(i);
    }
}
