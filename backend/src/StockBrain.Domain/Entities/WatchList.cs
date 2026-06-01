using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class WatchList : BaseEntity
{
    public decimal? TargetPrice { get; set; }
    public string? Reason { get; set; }
    public bool AlertEnabled { get; set; }

    public Guid StockId { get; set; }
    public Stock Stock { get; set; } = null!;
}
