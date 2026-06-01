using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Trade : BaseEntity
{
    public TradeAction Action { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount => Price * Quantity;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public TradeExecution Execution { get; set; } = TradeExecution.OnPlan;
    public DateTime TradeDate { get; set; } = DateTime.UtcNow;

    public Guid StockId { get; set; }
    public Stock Stock { get; set; } = null!;

    public Guid? InsightId { get; set; }
    public Insight? Insight { get; set; }

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}

public enum TradeAction
{
    Buy,
    Sell,
    AddPosition,
    ReducePosition
}

public enum TradeExecution
{
    OnPlan,
    OffPlan
}
