namespace BrewHaven.Infrastructure.Security;

/// <summary>
/// Role checks for repository methods, so a role can't run an action just because a button was reachable.
/// Throws <see cref="UnauthorizedAccessException"/> when the signed-in user's role isn't allowed.
/// </summary>
public static class RoleGuard
{
    public const string SuperAdmin = "Super Admin";
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Staff = "Staff";

    /// <summary>The signed-in user, if their role is one of <paramref name="roles"/>.</summary>
    public static UserAccount Require(params string[] roles)
    {
        UserAccount user = Session.CurrentUser ?? throw new UnauthorizedAccessException("You are not signed in.");
        if (!roles.Contains(user.RoleName)) throw new UnauthorizedAccessException($"The {user.RoleName} role can't do this.");
        return user;
    }

    /// <summary>
    /// The branch a query may see: Super Admin / Admin get <paramref name="requested"/> (null = all branches);
    /// Manager / Staff always get their own branch (0 when none is set, which matches nothing).
    /// </summary>
    public static int? ScopeBranch(UserAccount user, int? requested) =>
        user.RoleName is Manager or Staff ? user.BranchId ?? 0 : requested is > 0 ? requested : null;

    /// <summary>A Manager's own branch; throws when the account has no branch.</summary>
    public static int OwnBranch(UserAccount user) =>
        user.BranchId ?? throw new UnauthorizedAccessException("Your account isn't assigned to a branch. Ask an Admin to set your branch.");
}
