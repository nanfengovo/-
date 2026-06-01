using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Note : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Directory { get; set; }
    public bool IsPinned { get; set; }

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    public ICollection<EntityLink> Links { get; set; } = new List<EntityLink>();
}
