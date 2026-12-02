namespace BrewHaven.Domain.Rules;

/// <summary>
/// Archive (soft delete) rules shared by the repositories and the Archive page: which record types can be archived,
/// which types each role may see / restore on the Archive page, and the reason length.
/// Financial and audit records (Orders, OrderItems, Payments, RewardRedemptions, StockMovements, CustomerActions,
/// ActivityLog) are never archivable, so they have no type here.
/// </summary>
public static class ArchiveRules
{
    // Entity types (vw_ArchivedItems.EntityType). The Archive page and ArchiveRepository only accept these values.
    public const string Tenant = "Tenant";
    public const string Subscription = "Subscription";
    public const string User = "User";
    public const string Branch = "Branch";
    public const string Customer = "Customer";
    public const string Feedback = "Feedback";
    public const string Inventory = "Inventory";

    public static readonly IReadOnlyList<string> AllTypes = [Tenant, Subscription, User, Branch, Customer, Feedback, Inventory];

    public const int ReasonMaxLength = 250;

    public const string ConfirmText = "Archive this record? You can restore it later from the Archive page.";

    /// <summary>
    /// The archived types a role sees on the Archive page (and may restore). Staff has none: Staff can archive customers
    /// on their pages, and a Manager restores them.
    /// </summary>
    public static IReadOnlyList<string> VisibleTo(string role) => role switch
    {
        "Super Admin" => [Tenant, Subscription, User, Branch],
        "Admin" => [Subscription, User, Branch, Feedback],
        "Manager" => [Customer, Inventory],
        _ => [],
    };

    /// <summary>True when the role has the Archive page.</summary>
    public static bool HasArchivePage(string role) => VisibleTo(role).Count > 0;

    /// <summary>Readable plural for summaries ("3 Users").</summary>
    public static string Plural(string type) => type switch
    {
        Inventory => "Inventory items",
        Feedback => "Feedback / Concerns",
        Subscription => "Subscriptions",
        _ => type + "s",
    };

    /// <summary>Trims the optional reason; blank becomes null. Throws when it is longer than <see cref="ReasonMaxLength"/>.</summary>
    public static string? NormalizeReason(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) return null;
        string trimmed = reason.Trim();
        if (trimmed.Length > ReasonMaxLength) throw new ArgumentException($"The reason can be at most {ReasonMaxLength} characters.");
        return trimmed;
    }
}
