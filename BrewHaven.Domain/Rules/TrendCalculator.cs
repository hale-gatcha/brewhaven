using BrewHaven.Domain.Models;

namespace BrewHaven.Domain.Rules;

/// <summary>Trend % and the date ranges the dashboards compare. Pure functions, no database.</summary>
public static class TrendCalculator
{
    /// <summary>
    /// Trend % = ((current - previous) / previous) * 100, rounded to a whole number.
    /// previous = 0: "+0%" when current is also 0, otherwise "New" (no divide-by-zero).
    /// </summary>
    public static TrendInfo Compute(decimal current, decimal previous)
    {
        if (previous == 0)
            return current == 0 ? new TrendInfo(TrendDirection.Flat, "+0%", 0) : new TrendInfo(TrendDirection.Up, "New", null);

        decimal percent = Math.Round((current - previous) / Math.Abs(previous) * 100m, 0, MidpointRounding.AwayFromZero);
        if (percent == 0) return new TrendInfo(TrendDirection.Flat, "+0%", 0);
        return percent > 0
            ? new TrendInfo(TrendDirection.Up, $"+{percent:0}%", percent)
            : new TrendInfo(TrendDirection.Down, $"{percent:0}%", percent);
    }

    /// <summary>Index 0 = Monday ... 6 = Sunday.</summary>
    public static int MondayIndex(DateTime date) => ((int)date.DayOfWeek + 6) % 7;

    public static DateTime StartOfWeek(DateTime date) => date.Date.AddDays(-MondayIndex(date));

    public static DateTime StartOfMonth(DateTime date) => new(date.Year, date.Month, 1);

    /// <summary>This month so far (1st to end of today) and the same number of days of last month (never past last month's end).</summary>
    public static (DateRange Current, DateRange Previous) MonthToDate(DateTime now)
    {
        DateTime start = StartOfMonth(now), end = now.Date.AddDays(1);
        DateTime prevStart = start.AddMonths(-1);
        DateTime prevEnd = prevStart.Add(end - start);
        if (prevEnd > start) prevEnd = start;
        return (new DateRange(start, end), new DateRange(prevStart, prevEnd));
    }

    /// <summary>This week so far (Monday to end of today) and the same days of last week.</summary>
    public static (DateRange Current, DateRange Previous) WeekToDate(DateTime now)
    {
        DateTime start = StartOfWeek(now), end = now.Date.AddDays(1);
        return (new DateRange(start, end), new DateRange(start.AddDays(-7), end.AddDays(-7)));
    }

    /// <summary>Today and yesterday.</summary>
    public static (DateRange Current, DateRange Previous) Today(DateTime now)
    {
        DateTime today = now.Date;
        return (new DateRange(today, today.AddDays(1)), new DateRange(today.AddDays(-1), today));
    }
}
