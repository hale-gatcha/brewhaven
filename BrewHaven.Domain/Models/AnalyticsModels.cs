namespace BrewHaven.Domain.Models;

/// <summary>How the Sales Trend and Customer Retention graphs group dates.</summary>
public enum TimeGrouping { Day, Week, Month }

/// <summary>One bucket of a time series: [Start, End) plus its values.</summary>
public sealed record TimeBucket(DateTime Start, DateTime End, decimal Value, int Count);

public sealed record NamedValue(int Id, string Name, decimal Value, int Count);

public sealed record HourValue(int Hour, int Orders, decimal Sales);

public sealed record RetentionBucket(DateTime Start, DateTime End, int NewCustomers, int Returning);

/// <summary>Everything the Analytics tab draws, loaded per graph so one failure doesn't block the others.</summary>
public sealed record AnalyticsFilter(DateTime From, DateTime To, int? BranchId, TimeGrouping Grouping)
{
    /// <summary>Exclusive end (the day after <see cref="To"/>).</summary>
    public DateTime ToExclusive => To.Date.AddDays(1);
}
