using StockBrain.Domain.Common;

namespace StockBrain.Domain.Entities;

public class Insight : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Thesis { get; set; }
    public int Confidence { get; set; }
    public InsightStatus Status { get; set; } = InsightStatus.Pending;
    public InsightVerification? Verification { get; set; }
    public string? VerificationNotes { get; set; }

    public Guid? StockId { get; set; }
    public Stock? Stock { get; set; }

    public Guid? ArticleId { get; set; }
    public Article? Article { get; set; }

    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}

public enum InsightStatus
{
    Pending,
    Verified,
    Invalidated
}

public enum InsightVerification
{
    Correct,
    PartiallyCorrect,
    Incorrect
}
