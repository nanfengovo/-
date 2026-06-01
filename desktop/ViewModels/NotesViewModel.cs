using System.Collections.ObjectModel;
using System.Threading.Tasks;
using StockBrain.Desktop.Models;
using StockBrain.Desktop.Services;

namespace StockBrain.Desktop.ViewModels;

public class NotesViewModel : ViewModelBase
{
    private readonly ApiService _api;

    public ObservableCollection<Note> Notes { get; } = new();

    public NotesViewModel(ApiService api)
    {
        _api = api;
    }

    public async Task LoadAsync()
    {
        var notes = await _api.GetNotesAsync();
        Notes.Clear();
        foreach (var n in notes)
            Notes.Add(n);
    }
}
