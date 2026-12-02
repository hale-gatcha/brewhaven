using Microsoft.Data.SqlClient;
using System.Data;
using BrewHaven.Infrastructure.Logging;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// The Archive page: lists archived records (from the vw_ArchivedItems view of each tenant database, plus archived tenants
/// from MasterCRM), shows one record's details, and restores records.
///
/// Access is enforced here, not only by hiding the page: every call checks the signed-in role against
/// <see cref="ArchiveRules.VisibleTo"/>, an Admin only sees / restores Manager and Staff accounts, and a Manager only sees /
/// restores inventory of their own branch. Each shop has its own database, so "own tenant only" is the database the user
/// signed in to; the Super Admin is the only role that reads the other shops' databases (Subscriptions, Users, Branches).
///
/// Table names are never built from input: <see cref="Restore"/> and <see cref="GetDetails"/> switch on the entity type and
/// use fixed SQL per type; every value is a parameter.
/// </summary>
public sealed class ArchiveRepository
{
    private readonly TenantRepository tenants = new();

    // ---- List --------------------------------------------------------------------------------------------------

    /// <summary>
    /// Archived records the signed-in role may see, newest first. Columns: EntityType, EntityId, DisplayName, TenantId, Tenant,
    /// Branch, ArchivedAt, ArchivedBy, Reason. Shops that couldn't be read (Super Admin) are listed in Warnings.
    /// </summary>
    public ArchiveListResult GetArchived(ArchiveFilter filter)
    {
        UserAccount user = RequireArchivePage();
        IReadOnlyList<string> allowed = ArchiveRules.VisibleTo(user.RoleName);
        string[] types = filter.Type is null ? [.. allowed]
            : allowed.Contains(filter.Type) ? [filter.Type]
            : throw new UnauthorizedAccessException($"The {user.RoleName} role can't see archived {ArchiveRules.Plural(filter.Type).ToLowerInvariant()}.");

        var result = new ArchiveListResult { Rows = NewListTable() };
        if (user.RoleName == RoleGuard.SuperAdmin)
        {
            if (types.Contains(ArchiveRules.Tenant))
            {
                try
                {
                    foreach (DataRow t in tenants.GetArchived(filter.From, filter.To).Rows)
                        result.Rows.Rows.Add(ArchiveRules.Tenant, (int)t["TenantId"], $"{t["ShopName"]} ({t["TenantCode"]})",
                            (int)t["TenantId"], (string)t["ShopName"], "", t["ArchivedAt"], t["ArchivedBy"], t["ArchiveReason"]);
                }
                catch (Exception ex) { result.Warnings.Add($"MasterCRM (archived tenants): {ex.Message}"); }
            }
            string[] databaseTypes = types.Where(t => t != ArchiveRules.Tenant).ToArray();
            if (databaseTypes.Length > 0)
            {
                foreach (Tenant shop in tenants.GetActiveTenants())
                {
                    try
                    {
                        using (BeginTenantScope(shop))
                        {
                            EnsureSchema();
                            AddViewRows(result.Rows, databaseTypes, filter, shop, managedOnly: false, ownBranch: null);
                        }
                    }
                    catch (Exception ex) { result.Warnings.Add($"{shop.ShopName}: {ex.Message}"); }
                }
            }
        }
        else
        {
            EnsureSchema();
            Tenant home = CurrentTenant ?? throw new InvalidOperationException("No shop is selected. Log in again.");
            int? ownBranch = user.RoleName == RoleGuard.Manager ? RoleGuard.OwnBranch(user) : null;
            AddViewRows(result.Rows, types, filter, home, managedOnly: user.RoleName == RoleGuard.Admin, ownBranch);
        }

        result.Rows.DefaultView.Sort = "ArchivedAt DESC";
        var sorted = new ArchiveListResult { Rows = result.Rows.DefaultView.ToTable() };
        sorted.Warnings.AddRange(result.Warnings);
        return sorted;
    }

    /// <summary>How many archived records the signed-in role can see (sidebar badge). 0 for roles without the page.</summary>
    public int CountVisible()
    {
        string role = Session.CurrentUser?.RoleName ?? "";
        return ArchiveRules.HasArchivePage(role) ? GetArchived(new ArchiveFilter()).Rows.Rows.Count : 0;
    }

    private static DataTable NewListTable()
    {
        var t = new DataTable();
        t.Columns.Add("EntityType", typeof(string));
        t.Columns.Add("EntityId", typeof(int));
        t.Columns.Add("DisplayName", typeof(string));
        t.Columns.Add("TenantId", typeof(int));
        t.Columns.Add("Tenant", typeof(string));
        t.Columns.Add("Branch", typeof(string));
        t.Columns.Add("ArchivedAt", typeof(DateTime));
        t.Columns.Add("ArchivedBy", typeof(string));
        t.Columns.Add("Reason", typeof(string));
        return t;
    }

    /// <summary>Reads vw_ArchivedItems of the current database (whitelisted types only) into <paramref name="rows"/>.</summary>
    private static void AddViewRows(DataTable rows, string[] types, ArchiveFilter filter, Tenant shop, bool managedOnly, int? ownBranch)
    {
        // Up to 7 fixed type parameters (unused ones are NULL): the type names never become SQL text.
        string?[] padded = [.. types.Where(ArchiveRules.AllTypes.Contains), .. Enumerable.Repeat<string?>(null, 7)];
        DataTable t = Query("""
            SELECT EntityType, EntityId, DisplayName, BranchName, ArchivedAt, ArchivedByName, ArchiveReason
            FROM dbo.vw_ArchivedItems
            WHERE EntityType IN (@T0, @T1, @T2, @T3, @T4, @T5, @T6)
              AND (@From IS NULL OR ArchivedAt >= @From) AND (@To IS NULL OR ArchivedAt < @To)
              AND (@ManagedOnly = 0 OR EntityType <> N'User' OR SubType IN (N'Manager', N'Staff'))
              AND (@OwnBranch IS NULL OR EntityType <> N'Inventory' OR BranchId = @OwnBranch)
            """,
            P("@T0", SqlDbType.NVarChar, padded[0], 20), P("@T1", SqlDbType.NVarChar, padded[1], 20),
            P("@T2", SqlDbType.NVarChar, padded[2], 20), P("@T3", SqlDbType.NVarChar, padded[3], 20),
            P("@T4", SqlDbType.NVarChar, padded[4], 20), P("@T5", SqlDbType.NVarChar, padded[5], 20),
            P("@T6", SqlDbType.NVarChar, padded[6], 20),
            P("@From", SqlDbType.DateTime2, filter.From?.Date), P("@To", SqlDbType.DateTime2, filter.To?.Date.AddDays(1)),
            P("@ManagedOnly", SqlDbType.Bit, managedOnly), P("@OwnBranch", SqlDbType.Int, ownBranch));
        foreach (DataRow r in t.Rows)
            rows.Rows.Add(r["EntityType"], r["EntityId"], r["DisplayName"], shop.TenantId, shop.ShopName,
                r["BranchName"] as string ?? "", r["ArchivedAt"], r["ArchivedByName"], r["ArchiveReason"]);
    }

    // ---- Details -----------------------------------------------------------------------------------------------

    /// <summary>Every field of one archived record (a different layout per type), or null when it is no longer archived.</summary>
    public ArchiveDetails? GetDetails(string entityType, int entityId, int tenantId)
    {
        UserAccount user = RequireType(entityType);
        if (entityType == ArchiveRules.Tenant) return tenants.GetArchivedDetails(entityId);

        return InTenant(user, tenantId, shop =>
        {
            EnsureSchema();
            (string sql, SqlParameter[] extra) = DetailsSql(entityType, user);
            DataTable t = Query(sql, [P("@Id", SqlDbType.Int, entityId), .. extra]);
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            var details = new ArchiveDetails
            {
                EntityType = entityType, Title = (string)r["Title"], TenantName = shop.ShopName,
                ArchivedAt = r["ArchivedAt"] as DateTime?, ArchivedBy = r["ArchivedByName"] as string, ArchiveReason = r["ArchiveReason"] as string,
            };
            foreach (DataColumn c in t.Columns)
            {
                if (c.ColumnName is "Title" or "ArchivedAt" or "ArchivedByName" or "ArchiveReason") continue;
                details.Fields.Add((c.ColumnName, Format(r[c])));
            }
            return details;
        });
    }

    /// <summary>Fixed details SQL per type. Columns other than Title / Archived* become label / value rows, in order.</summary>
    private static (string Sql, SqlParameter[] Extra) DetailsSql(string entityType, UserAccount user) => entityType switch
    {
        ArchiveRules.Subscription => ("""
            SELECT s.Name AS Title, s.Name AS [PLAN NAME], s.MonthlyPrice AS [MONTHLY PRICE], s.StartsAt AS [STARTS], s.EndsAt AS [ENDS],
                   CASE WHEN s.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS [STATUS],
                   CASE WHEN LEN(s.TermsAndConditions) > 400 THEN LEFT(s.TermsAndConditions, 400) + N'...' ELSE s.TermsAndConditions END AS [TERMS & CONDITIONS],
                   s.ArchivedAt, ab.FullName AS ArchivedByName, s.ArchiveReason
            FROM Subscriptions s LEFT JOIN Users ab ON ab.UserId = s.ArchivedBy
            WHERE s.SubscriptionId = @Id AND s.IsArchived = 1
            """, []),
        ArchiveRules.User => ("""
            SELECT u.FullName AS Title, u.FullName AS [FULL NAME], u.Username AS [USERNAME], u.Email AS [EMAIL],
                   u.ContactNumber AS [CONTACT], r.RoleName AS [ROLE], b.BranchName AS [BRANCH],
                   CASE WHEN b.IsArchived = 1 THEN N'Archived (restore it before this user)' WHEN b.BranchId IS NULL THEN NULL ELSE N'Active' END AS [BRANCH STATUS],
                   CASE WHEN u.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS [ACCOUNT STATUS], u.CreatedAt AS [CREATED],
                   u.ArchivedAt, ab.FullName AS ArchivedByName, u.ArchiveReason
            FROM Users u
            INNER JOIN Roles r ON r.RoleId = u.RoleId
            LEFT JOIN Branches b ON b.BranchId = u.BranchId
            LEFT JOIN Users ab ON ab.UserId = u.ArchivedBy
            WHERE u.UserId = @Id AND u.IsArchived = 1 AND (@ManagedOnly = 0 OR r.RoleName IN (N'Manager', N'Staff'))
            """, [P("@ManagedOnly", SqlDbType.Bit, user.RoleName == RoleGuard.Admin)]),
        ArchiveRules.Branch => ("""
            SELECT br.BranchName AS Title, br.BranchName AS [BRANCH], br.Address AS [ADDRESS], br.ContactNumber AS [CONTACT],
                   m.FullName AS [BRANCH MANAGER], CASE WHEN br.IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS [STATUS],
                   br.CreatedAt AS [ADDED],
                   (SELECT COUNT(*) FROM Users u WHERE u.BranchId = br.BranchId AND u.IsArchived = 0) AS [ACTIVE USERS],
                   (SELECT COUNT(*) FROM Orders o WHERE o.BranchId = br.BranchId) AS [ORDERS ON RECORD],
                   br.ArchivedAt, ab.FullName AS ArchivedByName, br.ArchiveReason
            FROM Branches br
            LEFT JOIN Users m ON m.UserId = br.ManagerUserId
            LEFT JOIN Users ab ON ab.UserId = br.ArchivedBy
            WHERE br.BranchId = @Id AND br.IsArchived = 1
            """, []),
        ArchiveRules.Customer => ("""
            SELECT c.FullName AS Title, c.CustomerCode AS [CUSTOMER CODE], c.FullName AS [FULL NAME], c.ContactNumber AS [CONTACT],
                   c.Email AS [EMAIL], c.Birthdate AS [BIRTHDATE], c.LoyaltyPoints AS [LOYALTY POINTS],
                   DATEADD(MINUTE, DATEDIFF(MINUTE, SYSUTCDATETIME(), SYSDATETIME()), c.CreatedAt) AS [REGISTERED],
                   (SELECT COUNT(*) FROM Orders o WHERE o.CustomerId = c.CustomerId) AS [ORDERS ON RECORD], c.Notes AS [NOTES],
                   c.ArchivedAt, ab.FullName AS ArchivedByName, c.ArchiveReason
            FROM Customers c LEFT JOIN Users ab ON ab.UserId = c.ArchivedBy
            WHERE c.CustomerId = @Id AND c.IsArchived = 1
            """, []),
        ArchiveRules.Feedback => ("""
            SELECT f.Type + N': ' + f.Subject AS Title, f.Type AS [TYPE], f.Category AS [CATEGORY], f.Subject AS [SUBJECT],
                   f.Status AS [STATUS], b.BranchName AS [BRANCH], COALESCE(c.FullName, f.GuestName, N'Walk-In') AS [CUSTOMER],
                   f.Rating AS [RATING], f.DateSubmitted AS [SUBMITTED], s.FullName AS [LOGGED BY],
                   CASE WHEN LEN(f.Message) > 400 THEN LEFT(f.Message, 400) + N'...' ELSE f.Message END AS [MESSAGE],
                   f.ResolutionNotes AS [RESOLUTION],
                   f.ArchivedAt, ab.FullName AS ArchivedByName, f.ArchiveReason
            FROM Feedback f
            INNER JOIN Branches b ON b.BranchId = f.BranchId
            LEFT JOIN Customers c ON c.CustomerId = f.CustomerId
            LEFT JOIN Users s ON s.UserId = f.SubmittedByUserId
            LEFT JOIN Users ab ON ab.UserId = f.ArchivedBy
            WHERE f.FeedbackId = @Id AND f.IsArchived = 1
            """, []),
        ArchiveRules.Inventory => ("""
            SELECT i.ItemName AS Title, i.ItemName AS [ITEM], i.Category AS [CATEGORY], b.BranchName AS [BRANCH],
                   CAST(i.Quantity AS NVARCHAR(12)) + ISNULL(N' ' + i.Unit, N'') AS [QUANTITY], i.ReorderLevel AS [REORDER LEVEL],
                   i.UnitCost AS [UNIT COST], i.Supplier AS [SUPPLIER], m.ItemName AS [MENU ITEM], i.UpdatedAt AS [LAST UPDATED],
                   i.ArchivedAt, ab.FullName AS ArchivedByName, i.ArchiveReason
            FROM Inventory i
            INNER JOIN Branches b ON b.BranchId = i.BranchId
            LEFT JOIN MenuItems m ON m.MenuItemId = i.MenuItemId
            LEFT JOIN Users ab ON ab.UserId = i.ArchivedBy
            WHERE i.InventoryId = @Id AND i.IsArchived = 1 AND (@OwnBranch IS NULL OR i.BranchId = @OwnBranch)
            """, [P("@OwnBranch", SqlDbType.Int, user.RoleName == RoleGuard.Manager ? RoleGuard.OwnBranch(user) : null)]),
        _ => throw new UnauthorizedAccessException("Unknown archive type."),
    };

    private static string Format(object value) => value switch
    {
        DBNull or null => "-",
        DateTime d when d.TimeOfDay == TimeSpan.Zero => d.ToString("MMMM d, yyyy"),
        DateTime d => d.ToString("MMMM d, yyyy  h:mm tt"),
        decimal m => m.ToString("N2"),
        string s when s.Trim().Length == 0 => "-",
        _ => value.ToString() ?? "-",
    };

    // ---- Restore -----------------------------------------------------------------------------------------------

    /// <summary>
    /// Restores an archived record: IsArchived = 0 and the archive stamp cleared, in a transaction. Blocks (with a message for
    /// the user, as InvalidOperationException) when an active record already uses the same unique value, or when the parent
    /// (a user's / inventory item's / feedback entry's branch) is still archived. Logs the restore to the ActivityLog of the
    /// signed-in user's shop. Returns a readable name of the restored record.
    /// </summary>
    public string Restore(string entityType, int entityId, int tenantId)
    {
        UserAccount user = RequireType(entityType);
        Tenant home = CurrentTenant ?? throw new InvalidOperationException("No shop is selected. Log in again.");
        string name;
        int? branchId = null;
        string shopName = home.ShopName;

        if (entityType == ArchiveRules.Tenant)
        {
            name = tenants.Restore(entityId);
            shopName = name;
        }
        else
        {
            (name, branchId, shopName) = InTenant(user, tenantId, shop =>
            {
                EnsureSchema();
                using SqlConnection connection = CreateConnection();
                connection.Open();
                using SqlTransaction tx = connection.BeginTransaction();
                try
                {
                    (string restored, int? branch) = RestoreInTransaction(tx, entityType, entityId, user);
                    tx.Commit();
                    return (restored, branch, shop.ShopName);
                }
                catch (DuplicateRecordException ex)
                {
                    SafeRollback(tx);
                    throw new InvalidOperationException("An active record already uses the same name, username, email or code. " +
                        "Rename or archive that record first, then restore this one.", ex);
                }
                catch
                {
                    SafeRollback(tx);
                    throw;
                }
            });
        }

        bool otherShop = entityType == ArchiveRules.Tenant || shopName != home.ShopName;
        ActivityLogger.Log(ActivityLogger.Restored(entityType),
            $"{entityType} restored from the archive: {name}" + (otherShop ? $" ({shopName})" : ""),
            otherShop ? null : branchId);
        return name;
    }

    /// <summary>The per-type checks and UPDATE, inside the caller's transaction. Fixed table names only (whitelist).</summary>
    private static (string Name, int? BranchId) RestoreInTransaction(SqlTransaction tx, string entityType, int id, UserAccount user)
    {
        SqlParameter Id() => P("@Id", SqlDbType.Int, id);
        const string NotArchived = "This record is no longer archived (it may have been restored already).";

        switch (entityType)
        {
            case ArchiveRules.Subscription:
            {
                DataTable t = Query(tx, "SELECT Name FROM Subscriptions WITH (UPDLOCK) WHERE SubscriptionId = @Id AND IsArchived = 1", Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                string planName = (string)t.Rows[0]["Name"];
                if (Count(tx, "SELECT COUNT(*) FROM Subscriptions WHERE Name = @Name AND IsArchived = 0 AND SubscriptionId <> @Id",
                        P("@Name", SqlDbType.NVarChar, planName, 100), Id()) > 0)
                    throw new InvalidOperationException($"An active subscription plan named \"{planName}\" already exists. Rename or archive it first.");
                Execute(tx, """
                    UPDATE Subscriptions SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                    WHERE SubscriptionId = @Id AND IsArchived = 1
                    """, Id());
                return (planName, null);
            }
            case ArchiveRules.User:
            {
                DataTable t = Query(tx, """
                    SELECT u.FullName, u.Username, u.Email, u.BranchId, r.RoleName, b.BranchName, b.IsArchived AS BranchArchived
                    FROM Users u WITH (UPDLOCK)
                    INNER JOIN Roles r ON r.RoleId = u.RoleId
                    LEFT JOIN Branches b ON b.BranchId = u.BranchId
                    WHERE u.UserId = @Id AND u.IsArchived = 1
                    """, Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                DataRow r = t.Rows[0];
                string fullName = (string)r["FullName"], username = (string)r["Username"], email = (string)r["Email"];
                if (user.RoleName == RoleGuard.Admin && (string)r["RoleName"] is not ("Manager" or "Staff"))
                    throw new UnauthorizedAccessException("You can only restore Manager and Staff accounts.");
                if (Count(tx, "SELECT COUNT(*) FROM Users WHERE Username = @Username AND IsArchived = 0 AND UserId <> @Id",
                        P("@Username", SqlDbType.NVarChar, username, 50), Id()) > 0)
                    throw new InvalidOperationException($"The username \"{username}\" is already used by an active account. Change that account's username first.");
                if (Count(tx, "SELECT COUNT(*) FROM Users WHERE Email = @Email AND IsArchived = 0 AND UserId <> @Id",
                        P("@Email", SqlDbType.NVarChar, email, 254), Id()) > 0)
                    throw new InvalidOperationException($"The email \"{email}\" is already used by an active account. Change that account's email first.");
                if (r["BranchArchived"] is true)
                    throw new InvalidOperationException($"This user's branch \"{r["BranchName"]}\" is archived. Restore the branch first, then the user.");
                Execute(tx, """
                    UPDATE Users SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                    WHERE UserId = @Id AND IsArchived = 1
                    """, Id());
                return ($"{fullName} (@{username})", r["BranchId"] as int?);
            }
            case ArchiveRules.Branch:
            {
                DataTable t = Query(tx, "SELECT BranchName FROM Branches WITH (UPDLOCK) WHERE BranchId = @Id AND IsArchived = 1", Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                string branchName = (string)t.Rows[0]["BranchName"];
                if (Count(tx, "SELECT COUNT(*) FROM Branches WHERE BranchName = @Name AND IsArchived = 0 AND BranchId <> @Id",
                        P("@Name", SqlDbType.NVarChar, branchName, 100), Id()) > 0)
                    throw new InvalidOperationException($"An active branch named \"{branchName}\" already exists. Rename or archive it first.");
                Execute(tx, """
                    UPDATE Branches SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                    WHERE BranchId = @Id AND IsArchived = 1
                    """, Id());
                return (branchName, id);
            }
            case ArchiveRules.Customer:
            {
                DataTable t = Query(tx, """
                    SELECT FullName, ContactNumber, Email, CustomerCode FROM Customers WITH (UPDLOCK)
                    WHERE CustomerId = @Id AND IsArchived = 1
                    """, Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                DataRow r = t.Rows[0];
                string fullName = (string)r["FullName"];
                string? contact = r["ContactNumber"] as string, email = r["Email"] as string, code = r["CustomerCode"] as string;
                DataTable clash = Query(tx, """
                    SELECT TOP 1 FullName,
                           CASE WHEN @Contact IS NOT NULL AND ContactNumber = @Contact THEN N'contact number'
                                WHEN @Email IS NOT NULL AND Email = @Email THEN N'email'
                                ELSE N'customer code' END AS Field
                    FROM Customers
                    WHERE CustomerId <> @Id AND IsArchived = 0
                      AND ((@Contact IS NOT NULL AND ContactNumber = @Contact) OR (@Email IS NOT NULL AND Email = @Email)
                           OR (@Code IS NOT NULL AND CustomerCode = @Code))
                    """, P("@Contact", SqlDbType.NVarChar, contact, 11), P("@Email", SqlDbType.NVarChar, email, 254),
                    P("@Code", SqlDbType.NVarChar, code, 20), Id());
                if (clash.Rows.Count > 0)
                    throw new InvalidOperationException($"The {clash.Rows[0]["Field"]} of \"{fullName}\" is already used by the active customer " +
                        $"\"{clash.Rows[0]["FullName"]}\". Update or archive that customer first.");
                Execute(tx, """
                    UPDATE Customers SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                    WHERE CustomerId = @Id AND IsArchived = 1
                    """, Id());
                return (fullName + (contact is null ? "" : $" ({contact})"), null);
            }
            case ArchiveRules.Feedback:
            {
                DataTable t = Query(tx, """
                    SELECT f.Type, f.Subject, f.BranchId, b.BranchName, b.IsArchived AS BranchArchived
                    FROM Feedback f WITH (UPDLOCK) INNER JOIN Branches b ON b.BranchId = f.BranchId
                    WHERE f.FeedbackId = @Id AND f.IsArchived = 1
                    """, Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                DataRow r = t.Rows[0];
                if (r["BranchArchived"] is true)
                    throw new InvalidOperationException($"This entry's branch \"{r["BranchName"]}\" is archived. Restore the branch first.");
                Execute(tx, """
                    UPDATE Feedback SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                    WHERE FeedbackId = @Id AND IsArchived = 1
                    """, Id());
                return ($"{r["Type"]}: {r["Subject"]}", (int)r["BranchId"]);
            }
            case ArchiveRules.Inventory:
            {
                DataTable t = Query(tx, """
                    SELECT i.ItemName, i.BranchId, b.BranchName, b.IsArchived AS BranchArchived
                    FROM Inventory i WITH (UPDLOCK) INNER JOIN Branches b ON b.BranchId = i.BranchId
                    WHERE i.InventoryId = @Id AND i.IsArchived = 1
                    """, Id());
                if (t.Rows.Count == 0) throw new InvalidOperationException(NotArchived);
                DataRow r = t.Rows[0];
                string itemName = (string)r["ItemName"];
                int itemBranch = (int)r["BranchId"];
                if (user.RoleName == RoleGuard.Manager && itemBranch != RoleGuard.OwnBranch(user))
                    throw new UnauthorizedAccessException("You can only restore inventory items of your own branch.");
                if (r["BranchArchived"] is true)
                    throw new InvalidOperationException($"This item's branch \"{r["BranchName"]}\" is archived. Ask an Admin to restore the branch first.");
                if (Count(tx, "SELECT COUNT(*) FROM Inventory WHERE ItemName = @Name AND BranchId = @BranchId AND IsArchived = 0 AND InventoryId <> @Id",
                        P("@Name", SqlDbType.NVarChar, itemName, 100), P("@BranchId", SqlDbType.Int, itemBranch), Id()) > 0)
                    throw new InvalidOperationException($"\"{r["BranchName"]}\" already has an active inventory item named \"{itemName}\". Rename or archive it first.");
                Execute(tx, """
                    UPDATE Inventory SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL, UpdatedAt = SYSUTCDATETIME()
                    WHERE InventoryId = @Id AND IsArchived = 1
                    """, Id());
                return ($"{itemName} ({r["BranchName"]})", itemBranch);
            }
            default:
                throw new UnauthorizedAccessException("Unknown archive type.");
        }
    }

    private static int Count(SqlTransaction tx, string sql, params SqlParameter[] parameters) => Convert.ToInt32(Scalar(tx, sql, parameters));

    private static void SafeRollback(SqlTransaction tx)
    {
        try { tx.Rollback(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Archive restore rollback failed: {ex.Message}"); }
    }

    // ---- Access ------------------------------------------------------------------------------------------------

    private static UserAccount RequireArchivePage()
    {
        UserAccount user = Session.CurrentUser ?? throw new UnauthorizedAccessException("You are not signed in.");
        if (!ArchiveRules.HasArchivePage(user.RoleName)) throw new UnauthorizedAccessException($"The {user.RoleName} role doesn't have the Archive page.");
        return user;
    }

    /// <summary>The signed-in user, if their role may see / restore <paramref name="entityType"/>.</summary>
    private static UserAccount RequireType(string entityType)
    {
        UserAccount user = RequireArchivePage();
        if (!ArchiveRules.VisibleTo(user.RoleName).Contains(entityType))
            throw new UnauthorizedAccessException($"The {user.RoleName} role can't open or restore archived {ArchiveRules.Plural(entityType).ToLowerInvariant()}.");
        return user;
    }

    /// <summary>
    /// Runs <paramref name="work"/> against the right shop database: the Super Admin may target any active shop by id; every other
    /// role always uses the shop they signed in to (the id is ignored, so a forged id can't reach another tenant).
    /// </summary>
    private T InTenant<T>(UserAccount user, int tenantId, Func<Tenant, T> work)
    {
        Tenant home = CurrentTenant ?? throw new InvalidOperationException("No shop is selected. Log in again.");
        if (user.RoleName != RoleGuard.SuperAdmin || tenantId == home.TenantId) return work(home);
        Tenant shop = tenants.GetActiveById(tenantId)
            ?? throw new InvalidOperationException("That shop is archived or inactive. Restore the tenant first, then its records.");
        using (BeginTenantScope(shop)) return work(shop);
    }
}
