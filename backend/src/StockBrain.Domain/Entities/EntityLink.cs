using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class EntityLink : BaseEntity
{
    public string SourceType { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string TargetType { get; set; } = string.Empty;
    public Guid TargetId { get; set; }
    public string? Relation { get; set; }
}
