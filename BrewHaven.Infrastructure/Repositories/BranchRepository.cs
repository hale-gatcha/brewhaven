using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Branches of the signed-in shop: list, load, save and archive (archived branches are hidden from lists and pickers).</summary>
public sealed class BranchRepository
{
    /// <summary>Branches with their manager's name, user count and status (for the Manage Branches grid).</summary>
    public DataTable GetList()
    {
        EnsureSchema();   // adds Branches.ManagerUserId on older databases
        return Query("""
            SELECT b.BranchId, b.BranchName, ISNULL(b.Address, '') AS Address, ISNULL(b.ContactNumber, '') AS ContactNumber,
                   ISNULL(m.FullName, '-') AS Manager,
                   (SELECT COUNT(*) FROM Users u WHERE u.BranchId = b.BranchId AND u.IsArchived = 0) AS Users,
                   CASE WHEN b.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
            FROM Branches b
            LEFT JOIN Users m ON m.UserId = b.ManagerUserId
            WHERE b.IsArchived = 0
            ORDER BY b.BranchName
            """);
    }

    /// <summary>
    /// Branch id / name pairs, never archived ones (optionally only active ones). <paramref name="includeId"/> is always included
    /// so an edit dialog can still show the branch a record already points at.
    /// </summary>
    public DataTable GetLookup(bool activeOnly = false, int? includeId = null) =>
        Query("""
            SELECT BranchId, BranchName FROM Branches
            WHERE (IsArchived = 0 AND (@ActiveOnly = 0 OR IsActive = 1)) OR BranchId = @Include
            ORDER BY BranchName
            """,
            P("@ActiveOnly", SqlDbType.Bit, activeOnly), P("@Include", SqlDbType.Int, includeId));

    public Branch? GetById(int branchId)
    {
        DataTable t = Query("SELECT BranchId, BranchName, Address, ContactNumber, IsActive, ManagerUserId FROM Branches WHERE BranchId = @Id AND IsArchived = 0",
            P("@Id", SqlDbType.Int, branchId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new Branch
        {
            BranchId = (int)r["BranchId"], BranchName = (string)r["BranchName"], Address = r["Address"] as string,
            ContactNumber = r["ContactNumber"] as string, IsActive = (bool)r["IsActive"], ManagerUserId = r["ManagerUserId"] as int?,
        };
    }

    /// <summary>Active, not archived Manager accounts, plus the branch's current manager even if since deactivated.</summary>
    public DataTable GetManagerOptions(int? currentManagerId) => Query("""
        SELECT u.UserId, u.FullName + ' (' + u.Username + ')' AS DisplayName
        FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId
        WHERE (r.RoleName = 'Manager' AND u.IsActive = 1 AND u.IsArchived = 0) OR u.UserId = @Current
        ORDER BY u.FullName
        """, P("@Current", SqlDbType.Int, currentManagerId));

    public bool NameExists(string branchName, int excludeBranchId) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Branches WHERE BranchName = @Name AND BranchId <> @Id AND IsArchived = 0",
            P("@Name", SqlDbType.NVarChar, branchName, 100), P("@Id", SqlDbType.Int, excludeBranchId))) > 0;

    public void Insert(Branch b) => Execute("""
        INSERT INTO Branches (BranchName, Address, ContactNumber, ManagerUserId, IsActive)
        VALUES (@Name, @Address, @Contact, @ManagerId, @IsActive)
        """, Params(b));

    /// <summary>Returns false when the branch no longer exists.</summary>
    public bool Update(Branch b) => Execute("""
        UPDATE Branches SET BranchName = @Name, Address = @Address, ContactNumber = @Contact, ManagerUserId = @ManagerId, IsActive = @IsActive
        WHERE BranchId = @Id AND IsArchived = 0
        """, [.. Params(b), P("@Id", SqlDbType.Int, b.BranchId)]) > 0;

    private static Microsoft.Data.SqlClient.SqlParameter[] Params(Branch b) =>
    [
        P("@Name", SqlDbType.NVarChar, b.BranchName, 100),
        P("@Address", SqlDbType.NVarChar, b.Address, 255),
        P("@Contact", SqlDbType.NVarChar, b.ContactNumber, 11),
        P("@ManagerId", SqlDbType.Int, b.ManagerUserId),
        P("@IsActive", SqlDbType.Bit, b.IsActive),
    ];

    /// <summary>
    /// Active things still linked to a branch (not archived users, inventory items and feedback, plus the orders on record),
    /// for the warning shown before archiving. Archiving never breaks these links; it only hides the branch.
    /// </summary>
    public (int Users, int Orders, int Inventory, int Feedback) GetLinkedCounts(int branchId)
    {
        DataRow r = Query("""
            SELECT (SELECT COUNT(*) FROM Users WHERE BranchId = @Id AND IsArchived = 0) AS Users,
                   (SELECT COUNT(*) FROM Orders WHERE BranchId = @Id) AS Orders,
                   (SELECT COUNT(*) FROM Inventory WHERE BranchId = @Id AND IsArchived = 0) AS Inventory,
                   (SELECT COUNT(*) FROM Feedback WHERE BranchId = @Id AND IsArchived = 0) AS Feedback
            """, P("@Id", SqlDbType.Int, branchId)).Rows[0];
        return ((int)r["Users"], (int)r["Orders"], (int)r["Inventory"], (int)r["Feedback"]);
    }

    /// <summary>Archives a branch (Super Admin / Admin). Returns false when it was already archived or no longer exists.</summary>
    public bool Archive(int branchId, string? reason)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.SuperAdmin, RoleGuard.Admin);
        return Execute("""
            UPDATE Branches SET IsArchived = 1, ArchivedAt = @Now, ArchivedBy = @UserId, ArchiveReason = @Reason
            WHERE BranchId = @Id AND IsArchived = 0
            """, ArchiveParams(branchId, user.UserId, reason)) > 0;
    }
}
