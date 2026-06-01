using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Stock : BaseEntity
{
    public string Ticker { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Sector { get; set; }
    public string? Industry { get; set; }
    public string? Exchange { get; set; }
    public string? Currency { get; set; }

    public ICollection<Article> Articles { get; set; } = new List<Article>();
    public ICollection<Insight> Insights { get; set; } = new List<Insight>();
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    public ICollection<WatchList> WatchLists { get; set; } = new List<WatchList>();
}
