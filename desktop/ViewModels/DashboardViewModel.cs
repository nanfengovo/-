using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private string _totalStocks = "0";
    private string _totalArticles = "0";
    private string _totalInsights = "0";
    private string _totalTrades = "0";

    public string TotalStocks { get => _totalStocks; set => SetField(ref _totalStocks, value); }
    public string TotalArticles { get => _totalArticles; set => SetField(ref _totalArticles, value); }
    public string TotalInsights { get => _totalInsights; set => SetField(ref _totalInsights, value); }
    public string TotalTrades { get => _totalTrades; set => SetField(ref _totalTrades, value); }

    public ObservableCollection<Article> RecentArticles { get; } = new();
    public ObservableCollection<Insight> RecentInsights { get; } = new();

    public DashboardViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var stocks = await _api.GetStocksAsync();
        var articles = await _api.GetArticlesAsync();
        var insights = await _api.GetInsightsAsync();
        var trades = await _api.GetTradesAsync();

        TotalStocks = stocks.Count.ToString();
        TotalArticles = articles.Count.ToString();
        TotalInsights = insights.Count.ToString();
        TotalTrades = trades.Count.ToString();

        RecentArticles.Clear();
        foreach (var a in articles.Take(5))
            RecentArticles.Add(a);

        RecentInsights.Clear();
        foreach (var i in insights.Take(5))
            RecentInsights.Add(i);
    }
}
