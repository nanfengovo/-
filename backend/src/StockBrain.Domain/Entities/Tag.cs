using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Icon { get; set; }
    public Guid? ParentId { get; set; }
    public Tag? Parent { get; set; }

    public ICollection<Tag> Children { get; set; } = new List<Tag>();
    public ICollection<Article> Articles { get; set; } = new List<Article>();
    public ICollection<Insight> Insights { get; set; } = new List<Insight>();
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
