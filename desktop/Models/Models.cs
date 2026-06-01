namespace StockBrain.Desktop.Models;

public class Stock
{
    public Guid Id { get; set; }
    public string Ticker { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Sector { get; set; }
    public string? Industry { get; set; }
    public string? Exchange { get; set; }
    public string? Currency { get; set; }
}

public class Article
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Summary { get; set; }
    public string? Url { get; set; }
    public string? Source { get; set; }
    public string Type { get; set; } = "Article";
    public string Status { get; set; } = "Unread";
    public DateTime? PublishedAt { get; set; }
}

public class Insight
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Thesis { get; set; }
    public int Confidence { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Verification { get; set; }
    public string? VerificationNotes { get; set; }
}

public class Trade
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount => Price * Quantity;
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public string Execution { get; set; } = "OnPlan";
    public DateTime TradeDate { get; set; }
    public string StockTicker { get; set; } = string.Empty;
}

public class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public string? Icon { get; set; }
}

public class Note
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? Directory { get; set; }
    public bool IsPinned { get; set; }
}
