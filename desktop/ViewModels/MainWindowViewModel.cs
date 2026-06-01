using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private ViewModelBase? _currentView;

    public ObservableCollection<Stock> Stocks { get; } = new();
    public ObservableCollection<Article> Articles { get; } = new();
    public ObservableCollection<Insight> Insights { get; } = new();
    public ObservableCollection<Trade> Trades { get; } = new();
    public ObservableCollection<Note> Notes { get; } = new();

    public DashboardViewModel Dashboard { get; }
    public ArticlesViewModel ArticlesVm { get; }
    public StocksViewModel StocksVm { get; }
    public TradesViewModel TradesVm { get; }
    public InsightsViewModel InsightsVm { get; }
    public NotesViewModel NotesVm { get; }

    public ViewModelBase? CurrentView
    {
        get => _currentView;
        set => SetField(ref _currentView, value);
    }

    public MainWindowViewModel()
    {
        _api = new ApiService();
        Dashboard = new DashboardViewModel(_api);
        ArticlesVm = new ArticlesViewModel(_api);
        StocksVm = new StocksViewModel(_api);
        TradesVm = new TradesViewModel(_api);
        InsightsVm = new InsightsViewModel(_api);
        NotesVm = new NotesViewModel(_api);
        CurrentView = Dashboard;
    }

    public void NavigateTo(string viewName)
    {
        CurrentView = viewName switch
        {
            "Dashboard" => Dashboard,
            "Articles" => ArticlesVm,
            "Stocks" => StocksVm,
            "Trades" => TradesVm,
            "Insights" => InsightsVm,
            "Notes" => NotesVm,
            _ => Dashboard
        };
    }

    public async Task LoadAllAsync()
    {
        await Dashboard.LoadAsync();
    }
}
