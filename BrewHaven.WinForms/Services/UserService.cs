using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Manage Users: what the user screens need, on top of <see cref="UserRepository"/> and <see cref="BranchRepository"/>.</summary>
public sealed class UserService
{
    private readonly UserRepository users = new();
    private readonly BranchRepository branches = new();

    /// <summary>True for the Admin role: limited to Manager and Staff accounts.</summary>
    public static bool AdminRestricted => UserRepository.AdminRestricted;

    /// <summary>Changes the signed-in user's own password. False when the current password is wrong; logs the change on success.</summary>
    public bool ChangeOwnPassword(UserAccount user, string currentPassword, string newPassword)
    {
        if (!users.ChangeOwnPassword(user.UserId, currentPassword, newPassword)) return false;
        ActivityLogger.Log(ActivityLogger.UserUpdated, $"{user.FullName} changed their password");
        return true;
    }

    public DataTable GetList() => users.GetList();
    public (AppUser User, string RoleName)? Get(int userId) => users.GetById(userId);
    public DataTable GetRoleOptions() => users.GetRoleOptions();

    /// <summary>Active branches, plus <paramref name="currentBranchId"/> even if it has since been deactivated.</summary>
    public DataTable GetBranchOptions(int? currentBranchId) => branches.GetLookup(activeOnly: true, includeId: currentBranchId);

    public (bool UsernameTaken, bool EmailTaken) CheckDuplicates(string username, string email, int excludeUserId) =>
        users.CheckDuplicates(username, email, excludeUserId);

    /// <summary>Creates (UserId 0, password required) or updates an account (password optional). Returns false when nothing was saved.</summary>
    public bool Save(AppUser user, string? password)
    {
        if (user.UserId == 0)
        {
            users.Insert(user, password!);
            ActivityLogger.Log(ActivityLogger.UserCreated, $"New user registered: {user.FullName} (@{user.Username})", user.BranchId);
            return true;
        }
        bool saved = users.Update(user, password);
        if (saved) ActivityLogger.Log(ActivityLogger.UserUpdated, $"User updated: {user.FullName} (@{user.Username})", user.BranchId);
        return saved;
    }

    /// <summary>
    /// Archives an account. Returns false when nothing was archived (already archived, or an Admin targeted a non Manager /
    /// Staff account). Throws InvalidOperationException for the signed-in account.
    /// </summary>
    public bool Archive(int userId, string? reason)
    {
        var existing = users.GetById(userId);
        bool archived = users.Archive(userId, reason);
        if (archived && existing is { } e)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.User),
                $"User archived: {e.User.FullName} ({e.RoleName}){BranchService.ReasonSuffix(reason)}", e.User.BranchId);
        return archived;
    }
}
