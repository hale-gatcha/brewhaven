using BrewHaven.Infrastructure.Repositories;

namespace BrewHaven.Infrastructure.Logging;

/// <summary>
/// Writes ActivityLog rows for the Super Admin dashboard. Logging never breaks the action it records:
/// if the insert fails (e.g. the table is missing), the error is swallowed and only written to the debug output.
/// </summary>
public static class ActivityLogger
{
    // Activity types (ActivityLog.ActivityType). The dashboard picks an icon from the prefix (User / Branch / Subscription / Login).
    // Older databases may still hold "UserDeleted" / "BranchDeleted" / "SubscriptionDeleted" rows from before archiving existed.
    public const string UserCreated = "UserCreated";
    public const string UserUpdated = "UserUpdated";
    public const string BranchCreated = "BranchCreated";
    public const string BranchUpdated = "BranchUpdated";
    public const string SubscriptionCreated = "SubscriptionCreated";
    public const string SubscriptionUpdated = "SubscriptionUpdated";
    public const string SubscriptionRenewed = "SubscriptionRenewed";
    public const string Login = "Login";

    /// <summary>"UserArchived", "BranchArchived", ... for an archive of <paramref name="entityType"/> (an <see cref="ArchiveRules"/> type).</summary>
    public static string Archived(string entityType) => entityType + "Archived";

    /// <summary>"UserRestored", "BranchRestored", ... for a restore from the Archive page.</summary>
    public static string Restored(string entityType) => entityType + "Restored";

    /// <summary>Set to true to also record every successful login (can flood Recent Activities in a busy shop).</summary>
    public static bool LogLogins { get; set; } = false;

    private static readonly ActivityLogRepository Repository = new();

    /// <summary>Records an activity by the signed-in user, optionally about a branch (<paramref name="branchId"/>).</summary>
    public static void Log(string activityType, string description, int? branchId = null)
    {
        try
        {
            Repository.Insert(activityType, description, Session.CurrentUser?.UserId, branchId);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ActivityLogger: could not log '{activityType}': {ex.Message}");
        }
    }

    public static void LogLogin(UserAccount user)
    {
        if (!LogLogins) return;
        Log(Login, $"{user.FullName} ({user.RoleName}) logged in", user.BranchId);
    }
}
