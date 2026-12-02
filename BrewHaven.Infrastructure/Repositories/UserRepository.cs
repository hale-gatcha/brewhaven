using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// User accounts: sign-in and Manage Users. An Admin may only see, create, edit and archive Manager and Staff accounts;
/// that rule is applied in these queries (Super Admin is unrestricted). Archived accounts are hidden everywhere and can't
/// sign in; they are restored from the Archive page (<see cref="ArchiveRepository"/>).
/// </summary>
public sealed class UserRepository
{
    /// <summary>True for the Admin role (limited to Manager / Staff accounts).</summary>
    public static bool AdminRestricted => Session.CurrentUser?.RoleName == "Admin";

    // ---- Sign-in -------------------------------------------------------------------------------------------

    /// <summary>The active account with this username (role name included), or null.</summary>
    public UserAccount? Authenticate(string username)
    {
        DataTable t = Query("""
            SELECT u.UserId, u.RoleId, u.BranchId, u.Username, u.FullName, r.RoleName
            FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId
            WHERE u.Username = @Username AND u.IsActive = 1 AND u.IsArchived = 0
            """, P("@Username", SqlDbType.NVarChar, username.Trim(), 50));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new UserAccount
        {
            UserId = (int)r["UserId"], RoleId = (int)r["RoleId"], BranchId = r["BranchId"] as int?,
            Username = (string)r["Username"], FullName = (string)r["FullName"], RoleName = (string)r["RoleName"],
        };
    }

    /// <summary>
    /// The stored PBKDF2 hash of an active account with this username, and whether that account is archived; null when
    /// there is no such active account. An active (not archived) account wins over an archived one with the same username.
    /// </summary>
    public (string Hash, bool Archived)? GetLoginCheck(string username)
    {
        DataTable t = Query("""
            SELECT TOP 1 PasswordHash, IsArchived FROM Users
            WHERE Username = @Username AND IsActive = 1
            ORDER BY IsArchived, ArchivedAt DESC
            """, P("@Username", SqlDbType.NVarChar, username.Trim(), 50));
        if (t.Rows.Count == 0) return null;
        return ((string)t.Rows[0]["PasswordHash"], (bool)t.Rows[0]["IsArchived"]);
    }

    // ---- Manage Users -------------------------------------------------------------------------------------------

    /// <summary>Accounts with role, branch and status (Admin: only Manager / Staff).</summary>
    public DataTable GetList()
    {
        EnsureSchema();
        return Query("""
            SELECT u.UserId, u.FullName, u.Username, u.Email, u.ContactNumber, r.RoleName AS Role,
                   ISNULL(b.BranchName, '-') AS Branch,
                   CASE WHEN u.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
            FROM Users u
            INNER JOIN Roles r ON r.RoleId = u.RoleId
            LEFT JOIN Branches b ON b.BranchId = u.BranchId
            WHERE u.IsArchived = 0 AND (@ManagedOnly = 0 OR r.RoleName IN ('Manager', 'Staff'))
            ORDER BY u.FullName
            """, P("@ManagedOnly", SqlDbType.Bit, AdminRestricted));
    }

    /// <summary>One account and its role name, or null. Throws when an Admin opens a non Manager / Staff account.</summary>
    public (AppUser User, string RoleName)? GetById(int userId)
    {
        DataTable t = Query("""
            SELECT u.UserId, u.RoleId, u.BranchId, u.Username, u.FullName, u.Email, u.IsActive, u.CreatedAt, u.ContactNumber, r.RoleName
            FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId
            WHERE u.UserId = @Id AND u.IsArchived = 0
            """, P("@Id", SqlDbType.Int, userId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        string role = (string)r["RoleName"];
        if (AdminRestricted && role is not ("Manager" or "Staff"))
            throw new UnauthorizedAccessException("You can only edit Manager and Staff accounts.");
        var user = new AppUser
        {
            UserId = (int)r["UserId"], RoleId = (int)r["RoleId"], BranchId = r["BranchId"] as int?, Username = (string)r["Username"],
            FullName = (string)r["FullName"], Email = (string)r["Email"], IsActive = (bool)r["IsActive"], CreatedAt = (DateTime)r["CreatedAt"],
            ContactNumber = r["ContactNumber"] as string,
        };
        return (user, role);
    }

    /// <summary>Roles the signed-in user may assign (Admin: Manager and Staff only).</summary>
    public DataTable GetRoleOptions() =>
        Query("SELECT RoleId, RoleName FROM Roles WHERE @ManagedOnly = 0 OR RoleName IN ('Manager', 'Staff') ORDER BY RoleId",
            P("@ManagedOnly", SqlDbType.Bit, AdminRestricted));

    /// <summary>Whether another active (not archived) account already uses this username / email.</summary>
    public (bool UsernameTaken, bool EmailTaken) CheckDuplicates(string username, string email, int excludeUserId)
    {
        DataRow r = Query("""
            SELECT COUNT(CASE WHEN Username = @Username THEN 1 END) AS U, COUNT(CASE WHEN Email = @Email THEN 1 END) AS E
            FROM Users WHERE UserId <> @Id AND IsArchived = 0
            """, P("@Username", SqlDbType.NVarChar, username, 50), P("@Email", SqlDbType.NVarChar, email, 254),
            P("@Id", SqlDbType.Int, excludeUserId)).Rows[0];
        return ((int)r["U"] > 0, (int)r["E"] > 0);
    }

    public void Insert(AppUser u, string password) => Execute("""
        INSERT INTO Users (FullName, Username, Email, ContactNumber, RoleId, BranchId, IsActive, PasswordHash)
        VALUES (@FullName, @Username, @Email, @Contact, @RoleId, @BranchId, @IsActive, @PasswordHash)
        """, [.. Params(u), P("@PasswordHash", SqlDbType.NVarChar, PasswordHasher.Hash(password), 512)]);

    /// <summary>
    /// Updates an account (and its password when <paramref name="newPassword"/> is given). Returns false when nothing was
    /// saved: the account no longer exists, or an Admin tried to change a non Manager / Staff account.
    /// </summary>
    public bool Update(AppUser u, string? newPassword)
    {
        bool changePassword = !string.IsNullOrEmpty(newPassword);
        string sql = $"""
            UPDATE Users SET FullName = @FullName, Username = @Username, Email = @Email, ContactNumber = @Contact,
                   RoleId = @RoleId, BranchId = @BranchId, IsActive = @IsActive{(changePassword ? ", PasswordHash = @PasswordHash" : "")}
            WHERE UserId = @Id AND IsArchived = 0
              AND (@ManagedOnly = 0 OR RoleId IN (SELECT RoleId FROM Roles WHERE RoleName IN ('Manager', 'Staff')))
            """;
        var parameters = new List<Microsoft.Data.SqlClient.SqlParameter>(Params(u))
        {
            P("@Id", SqlDbType.Int, u.UserId), P("@ManagedOnly", SqlDbType.Bit, AdminRestricted),
        };
        if (changePassword) parameters.Add(P("@PasswordHash", SqlDbType.NVarChar, PasswordHasher.Hash(newPassword!), 512));
        return Execute(sql, [.. parameters]) > 0;
    }

    /// <summary>
    /// The signed-in user changes their own password. Returns false when <paramref name="currentPassword"/> is wrong
    /// (or the account no longer exists); nothing is saved then.
    /// </summary>
    public bool ChangeOwnPassword(int userId, string currentPassword, string newPassword)
    {
        string? hash = Scalar("SELECT PasswordHash FROM Users WHERE UserId = @Id AND IsActive = 1 AND IsArchived = 0", P("@Id", SqlDbType.Int, userId)) as string;
        if (hash is null || !PasswordHasher.Verify(currentPassword, hash)) return false;
        return Execute("UPDATE Users SET PasswordHash = @Hash WHERE UserId = @Id",
            P("@Hash", SqlDbType.NVarChar, PasswordHasher.Hash(newPassword), 512), P("@Id", SqlDbType.Int, userId)) > 0;
    }

    private static Microsoft.Data.SqlClient.SqlParameter[] Params(AppUser u) =>
    [
        P("@FullName", SqlDbType.NVarChar, u.FullName, 100),
        P("@Username", SqlDbType.NVarChar, u.Username, 50),
        P("@Email", SqlDbType.NVarChar, u.Email, 254),
        P("@Contact", SqlDbType.NVarChar, u.ContactNumber, 11),
        P("@RoleId", SqlDbType.Int, u.RoleId),
        P("@BranchId", SqlDbType.Int, u.BranchId),
        P("@IsActive", SqlDbType.Bit, u.IsActive),
    ];

    /// <summary>
    /// Archives an account (soft delete: the row and its history stay). Super Admin / Admin only; nobody can archive their own
    /// signed-in account, and an Admin can only archive Manager / Staff accounts. Returns false when nothing was archived
    /// (already archived, gone, or an Admin targeted another role).
    /// </summary>
    public bool Archive(int userId, string? reason)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.SuperAdmin, RoleGuard.Admin);
        if (userId == user.UserId) throw new InvalidOperationException("You can't archive the account you are signed in with.");
        return Execute("""
            UPDATE Users SET IsArchived = 1, ArchivedAt = @Now, ArchivedBy = @UserId, ArchiveReason = @Reason
            WHERE UserId = @Id AND IsArchived = 0 AND UserId <> @UserId
              AND (@ManagedOnly = 0 OR RoleId IN (SELECT RoleId FROM Roles WHERE RoleName IN ('Manager', 'Staff')))
            """, [.. ArchiveParams(userId, user.UserId, reason), P("@ManagedOnly", SqlDbType.Bit, user.RoleName == RoleGuard.Admin)]) > 0;
    }
}
