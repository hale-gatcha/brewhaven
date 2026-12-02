namespace BrewHaven.Domain.Models;

// Small read-only models returned by DashboardRepository: one per dashboard widget.

/// <summary>A stat card value and the value it is compared with (previous period). <see cref="Extra"/> is an optional
/// second figure, such as the Open count on the Admin concern cards.</summary>
public sealed record StatResult(decimal Current, decimal Previous, int? Extra = null);

/// <summary>Seven values per series, Monday first (index 0 = Monday ... 6 = Sunday). Null = no data yet (future day).</summary>
public sealed record WeeklySeries(decimal?[] Current, decimal?[] Previous);

public sealed record ActivityEntry(int Id, string ActivityType, string Description, string? UserName, string? BranchName, DateTime CreatedAt);

public sealed record ConcernEntry(int FeedbackId, string Type, string Subject, string Status, string BranchName, DateTime DateSubmitted);

/// <summary>Feedback-type ratings: 4-5 Positive, 3 Neutral, 1-2 Negative.</summary>
public sealed record SentimentBreakdown(int Positive, int Neutral, int Negative)
{
    public int Total => Positive + Neutral + Negative;
    public decimal PositivePercent => Total == 0 ? 0 : Math.Round(Positive * 100m / Total, 0);
}

public sealed record TopMenuEntry(int MenuItemId, string ItemName, string? ImagePath, int QuantitySold, decimal Revenue);

public sealed record RecentOrderEntry(int OrderId, DateTime OrderDate, string OrderType, decimal Total, string CustomerName);

public sealed record LowStockEntry(int InventoryId, string ItemName, int Quantity, int ReorderLevel, string? Unit);

/// <summary>A list plus its full count (the bell badge shows the count, the pop-up shows the first few).</summary>
public sealed record CountedList<T>(int Count, IReadOnlyList<T> Items);

public enum TrendDirection { Up, Down, Flat }

/// <summary>How a stat card's trend line reads: arrow direction, text ("+12%", "-4%", "+0%", "New") and the raw percent.</summary>
public sealed record TrendInfo(TrendDirection Direction, string Text, decimal? Percent);

/// <summary>A half-open date range [From, To).</summary>
public readonly record struct DateRange(DateTime From, DateTime To);
