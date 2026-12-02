namespace BrewHaven.WinForms.Services;

/// <summary>Keys of the pages the shell can open (the same keys the sidebar uses).</summary>
public static class PageKeys
{
    public const string Dashboard = "Dashboard";
    public const string ManageUsers = "SA_Users";
    public const string ActivityLog = "SA_ActivityLog";          // not a sidebar item: Super Admin only
    public const string AdminFeedback = "AD_Feedback";
    public const string ViewSales = "MG_Sales";
    public const string Inventory = "MG_Inventory";
    public const string Promotions = "MG_Promotions";
    public const string RetentionActions = "MG_Retention";
    public const string CustomerRegistration = "ST_Customers";
    public const string Archive = "Archive";                     // Super Admin, Admin, Manager (not Staff)
}

/// <summary>A filter handed to a page when it's opened from a KPI: what to filter (<see cref="Kind"/>, <see cref="Value"/>) and the chip text.</summary>
public sealed record PageFilter(string Kind, string ChipText, string? Value = null)
{
    public const string ConcernType = "ConcernType";      // Value = Complaint / Inquiry / Feedback
    public const string LowStock = "LowStock";
    public const string ActivePromos = "ActivePromos";
    public const string RegisteredToday = "RegisteredToday";
    public const string ActiveUsers = "ActiveUsers";
    public const string WeeklySales = "WeeklySales";
    public const string AtRisk = "AtRisk";               // Value = days
}

/// <summary>A page that can start with a filter (shows a removable "Filtered: ... ✕" chip; removing it clears the filter).</summary>
public interface IFilterablePage
{
    void ApplyFilter(PageFilter filter);
}

/// <summary>
/// Opens pages from anywhere (KPI cards, links) through the main window. The main window only opens pages that are in the
/// signed-in role's sidebar, so <see cref="Navigate"/> returns false for a page the role can't access; callers then show a
/// read-only drill-down instead.
/// </summary>
public static class NavigationService
{
    private static Func<string, PageFilter?, bool>? navigate;
    private static Func<string, bool>? canOpen;

    /// <summary>Called by the main window when it opens (and again with nulls when it closes).</summary>
    public static void Register(Func<string, PageFilter?, bool>? navigateHandler, Func<string, bool>? canOpenHandler)
    {
        navigate = navigateHandler;
        canOpen = canOpenHandler;
    }

    /// <summary>True when the signed-in role has the page.</summary>
    public static bool CanOpen(string pageKey) => canOpen?.Invoke(pageKey) ?? false;

    /// <summary>Opens <paramref name="pageKey"/> with an optional filter. False when the role can't open it (nothing happens).</summary>
    public static bool Navigate(string pageKey, PageFilter? filter = null) => navigate?.Invoke(pageKey, filter) ?? false;
}
