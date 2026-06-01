using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Article : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Summary { get; set; }
    public string? Url { get; set; }
    public string? Source { get; set; }
    public ArticleType Type { get; set; } = ArticleType.Article;
    public ArticleStatus Status { get; set; } = ArticleStatus.Unread;
    public DateTime? PublishedAt { get; set; }

    public Guid? StockId { get; set; }
    public Stock? Stock { get; set; }

    public ICollection<Insight> Insights { get; set; } = new List<Insight>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}

public enum ArticleType
{
    Article,
    Video,
    Image,
    Note,
    Report,
    Tweet
}

public enum ArticleStatus
{
    Unread,
    Read,
    Favorite,
    Archived
}
