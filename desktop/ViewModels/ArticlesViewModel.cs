using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class ArticlesViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private string _searchText = "";

    public string SearchText { get => _searchText; set => SetField(ref _searchText, value); }
    public ObservableCollection<Article> Articles { get; } = new();

    public ArticlesViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var articles = await _api.GetArticlesAsync();
        Articles.Clear();
        foreach (var a in articles)
            Articles.Add(a);
    }

    public async Task SearchAsync()
    {
        var articles = await _api.GetArticlesAsync();
        Articles.Clear();
        foreach (var a in articles)
        {
            if (string.IsNullOrEmpty(SearchText) ||
                a.Title.Contains(SearchText, System.StringComparison.OrdinalIgnoreCase))
            {
                Articles.Add(a);
            }
        }
    }
}
