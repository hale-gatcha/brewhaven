using System.Globalization;

namespace BrewHaven.WinForms.Theme;

/// <summary>Number and date formats used on the dashboards.</summary>
public static class Fmt
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    public const string PesoSign = "₱";   // ₱

    /// <summary>₱125,580 (cards: no decimals).</summary>
    public static string Peso(decimal value) => PesoSign + Math.Round(value, 0, MidpointRounding.AwayFromZero).ToString("N0", Invariant);

    /// <summary>₱125,580.00 (tooltips, lists).</summary>
    public static string Peso2(decimal value) => PesoSign + value.ToString("N2", Invariant);

    /// <summary>₱1.2k / ₱3.4M for chart axes.</summary>
    public static string PesoCompact(decimal value) => PesoSign + Compact(value);

    public static string Compact(decimal value)
    {
        decimal abs = Math.Abs(value);
        if (abs >= 1_000_000) return (value / 1_000_000m).ToString("0.#", Invariant) + "M";
        if (abs >= 1_000) return (value / 1_000m).ToString("0.#", Invariant) + "k";
        return value.ToString("0", Invariant);
    }

    public static string Count(decimal value) => value.ToString("N0", Invariant);

    /// <summary>"Today, 2:15 PM", "Yesterday, 9:02 AM" or "Nov 28, 4:40 PM".</summary>
    public static string When(DateTime value)
    {
        DateTime today = DateTime.Today;
        string time = value.ToString("h:mm tt", Invariant);
        if (value.Date == today) return "Today, " + time;
        if (value.Date == today.AddDays(-1)) return "Yesterday, " + time;
        return value.ToString(value.Year == today.Year ? "MMM d" : "MMM d, yyyy", Invariant) + ", " + time;
    }

    public static string Time(DateTime value) => value.ToString("h:mm tt", Invariant);

    /// <summary>#ORD-1024</summary>
    public static string OrderNumber(int orderId) => "#ORD-" + orderId.ToString("0000", Invariant);
}
