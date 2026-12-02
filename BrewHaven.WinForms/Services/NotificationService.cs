namespace BrewHaven.WinForms.Services;

/// <summary>
/// What the top bar's bell shows for each role: Super Admin = today's activities, Admin = Open complaints and inquiries,
/// Manager = low-stock items in their branch. Staff has no bell.
/// </summary>
public sealed class NotificationService
{
    private const int PopupRows = 8;
    private readonly DashboardRepository repository = new();

    public static bool HasBell(string role) => role is "Super Admin" or "Admin" or "Manager";

    /// <summary>Runs the role's query (call it off the UI thread). Null for roles without a bell.</summary>
    public NotificationFeed? Load(string role) => role switch
    {
        "Super Admin" => Feed(repository.GetActivitiesToday(PopupRows), "Today's activities", ActivityListItem.FromActivity, "No activities yet today."),
        "Admin" => Feed(repository.GetOpenComplaintsAndInquiries(PopupRows), "Open complaints & inquiries", ActivityListItem.FromConcern, "No open complaints or inquiries."),
        "Manager" => Feed(repository.GetLowStockItems(PopupRows), "Low-stock items", ActivityListItem.FromLowStock, "Every item is above its reorder level."),
        _ => null,
    };

    /// <summary>Rows are created only when the pop-up opens (controls must be made on the UI thread).</summary>
    private static NotificationFeed Feed<T>(CountedList<T> list, string title, Func<T, ActivityListItem> row, string emptyText) =>
        new(title, list.Count, list.Items.Select(item => (Func<ActivityListItem>)(() => row(item))).ToList(), emptyText);
}
