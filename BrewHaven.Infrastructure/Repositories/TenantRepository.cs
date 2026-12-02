using Microsoft.Data.SqlClient;
using System.Data;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// Reads the shop directory (tenants) from the MasterCRM database. Archived tenants are hidden from the login screen and
/// the API, and block every login of that shop. MasterCRM can't reference a tenant database's Users table, so
/// Tenants.ArchivedBy stores a name ("Full Name (SHOPCODE)") instead of a user id.
/// </summary>
public sealed class TenantRepository
{
    private const string SelectSql = """
        SELECT TenantId, TenantCode, ShopName, ServerName, DatabaseName, DbUser, DbPassword, IsActive, CreatedAt
        FROM dbo.Tenants
        """;

    /// <summary>Same as Database/Migrations/MasterCRM/002_ArchiveTenants.sql: archive columns and a filtered unique TenantCode.</summary>
    private const string MasterSchemaSql = """
        IF COL_LENGTH('dbo.Tenants', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Tenants ADD IsArchived BIT NOT NULL CONSTRAINT DF_Tenants_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy NVARCHAR(150) NULL, ArchiveReason NVARCHAR(250) NULL');
        IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Tenants_Code')
            EXEC('ALTER TABLE dbo.Tenants DROP CONSTRAINT UQ_Tenants_Code');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Tenants_Code_Active')
            EXEC('CREATE UNIQUE INDEX UX_Tenants_Code_Active ON dbo.Tenants(TenantCode) WHERE IsArchived = 0');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tenants_IsArchived')
            EXEC('CREATE INDEX IX_Tenants_IsArchived ON dbo.Tenants(IsArchived) INCLUDE (ArchivedAt)');
        """;

    private static bool masterChecked;
    private static readonly object masterLock = new();

    /// <summary>Adds the archive columns to MasterCRM once per run (no-op when they already exist).</summary>
    public static void EnsureMasterSchema()
    {
        if (masterChecked) return;
        lock (masterLock)
        {
            if (masterChecked) return;
            using SqlConnection connection = DbHelper.CreateMasterConnection();
            using SqlCommand command = new(MasterSchemaSql, connection);
            connection.Open();
            command.ExecuteNonQuery();
            masterChecked = true;
        }
    }

    /// <summary>Active, not archived shops, by name (for the login screen and the Super Admin's Archive page).</summary>
    public List<Tenant> GetActiveTenants()
    {
        EnsureMasterSchema();
        return Read(SelectSql + " WHERE IsActive = 1 AND IsArchived = 0 ORDER BY ShopName");
    }

    /// <summary>One active, not archived shop by its code (e.g. TENANTA), or null. Used by the API's X-Tenant header.</summary>
    public Tenant? GetByCode(string tenantCode)
    {
        EnsureMasterSchema();
        return Read(SelectSql + " WHERE IsActive = 1 AND IsArchived = 0 AND TenantCode = @Code",
            new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = tenantCode }).FirstOrDefault();
    }

    /// <summary>One active, not archived shop by id, or null.</summary>
    public Tenant? GetActiveById(int tenantId)
    {
        EnsureMasterSchema();
        return Read(SelectSql + " WHERE IsActive = 1 AND IsArchived = 0 AND TenantId = @Id",
            new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId }).FirstOrDefault();
    }

    /// <summary>True when the shop has been archived (checked at every login, after the password is verified).</summary>
    public bool IsArchived(int tenantId)
    {
        EnsureMasterSchema();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        using SqlCommand command = new("SELECT IsArchived FROM dbo.Tenants WHERE TenantId = @Id", connection);
        command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId });
        connection.Open();
        return command.ExecuteScalar() is true;
    }

    /// <summary>The name of an archived shop (newest first), for the login screen's message when no active shop is left.</summary>
    public string? GetArchivedShopName()
    {
        EnsureMasterSchema();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        using SqlCommand command = new("SELECT TOP 1 ShopName FROM dbo.Tenants WHERE IsArchived = 1 ORDER BY ArchivedAt DESC", connection);
        connection.Open();
        return command.ExecuteScalar() as string;
    }

    // ---- Archive page (Super Admin) ---------------------------------------------------------------------------------

    /// <summary>Archived tenants in the Archive page's row shape (no connection details).</summary>
    public DataTable GetArchived(DateTime? from, DateTime? toInclusive)
    {
        EnsureMasterSchema();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        using SqlCommand command = new("""
            SELECT TenantId, TenantCode, ShopName, ArchivedAt, ArchivedBy, ArchiveReason
            FROM dbo.Tenants
            WHERE IsArchived = 1 AND (@From IS NULL OR ArchivedAt >= @From) AND (@To IS NULL OR ArchivedAt < @To)
            ORDER BY ArchivedAt DESC
            """, connection);
        command.Parameters.Add(new SqlParameter("@From", SqlDbType.DateTime2) { Value = (object?)from?.Date ?? DBNull.Value });
        command.Parameters.Add(new SqlParameter("@To", SqlDbType.DateTime2) { Value = (object?)toInclusive?.Date.AddDays(1) ?? DBNull.Value });
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    /// <summary>Read-only details of an archived tenant (never the database password).</summary>
    public ArchiveDetails? GetArchivedDetails(int tenantId)
    {
        EnsureMasterSchema();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        using SqlCommand command = new("""
            SELECT TenantCode, ShopName, ServerName, DatabaseName, IsActive, CreatedAt, ArchivedAt, ArchivedBy, ArchiveReason
            FROM dbo.Tenants WHERE TenantId = @Id AND IsArchived = 1
            """, connection);
        command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId });
        connection.Open();
        using SqlDataReader r = command.ExecuteReader();
        if (!r.Read()) return null;
        var details = new ArchiveDetails
        {
            EntityType = ArchiveRules.Tenant, Title = r.GetString(1), TenantName = r.GetString(1),
            ArchivedAt = r.IsDBNull(6) ? null : r.GetDateTime(6), ArchivedBy = r.IsDBNull(7) ? null : r.GetString(7),
            ArchiveReason = r.IsDBNull(8) ? null : r.GetString(8),
        };
        details.Fields.Add(("SHOP CODE", r.GetString(0)));
        details.Fields.Add(("SHOP NAME", r.GetString(1)));
        details.Fields.Add(("DATABASE", $"{r.GetString(3)} on {r.GetString(2)}"));
        details.Fields.Add(("STATUS", r.GetBoolean(4) ? "Active (archived)" : "Inactive (archived)"));
        details.Fields.Add(("CREATED", r.GetDateTime(5).ToLocalTime().ToString("MMMM d, yyyy")));
        return details;
    }

    /// <summary>
    /// Restores an archived tenant in a transaction. Blocks with a clear message when another active tenant already uses
    /// its code. Returns the shop name.
    /// </summary>
    public string Restore(int tenantId)
    {
        EnsureMasterSchema();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();
        try
        {
            string? shopName = null, code = null;
            using (SqlCommand read = new("SELECT ShopName, TenantCode FROM dbo.Tenants WITH (UPDLOCK) WHERE TenantId = @Id AND IsArchived = 1", connection, tx))
            {
                read.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId });
                using SqlDataReader r = read.ExecuteReader();
                if (r.Read()) { shopName = r.GetString(0); code = r.GetString(1); }
            }
            if (shopName is null || code is null) throw new InvalidOperationException("This tenant is no longer archived (it may have been restored already).");

            using (SqlCommand dup = new("SELECT COUNT(*) FROM dbo.Tenants WHERE TenantCode = @Code AND IsArchived = 0 AND TenantId <> @Id", connection, tx))
            {
                dup.Parameters.Add(new SqlParameter("@Code", SqlDbType.NVarChar, 20) { Value = code });
                dup.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId });
                if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                    throw new InvalidOperationException($"Another active tenant already uses the code \"{code}\". Archive or rename that tenant first.");
            }

            using (SqlCommand update = new("""
                UPDATE dbo.Tenants SET IsArchived = 0, ArchivedAt = NULL, ArchivedBy = NULL, ArchiveReason = NULL
                WHERE TenantId = @Id AND IsArchived = 1
                """, connection, tx))
            {
                update.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = tenantId });
                update.ExecuteNonQuery();
            }
            tx.Commit();
            return shopName;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static List<Tenant> Read(string sql, params SqlParameter[] parameters)
    {
        var tenants = new List<Tenant>();
        using SqlConnection connection = DbHelper.CreateMasterConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        using SqlDataReader r = command.ExecuteReader();
        while (r.Read())
            tenants.Add(new Tenant
            {
                TenantId = r.GetInt32(0), TenantCode = r.GetString(1), ShopName = r.GetString(2), ServerName = r.GetString(3),
                DatabaseName = r.GetString(4), DbUser = r.GetString(5), DbPassword = r.GetString(6), IsActive = r.GetBoolean(7),
                CreatedAt = r.GetDateTime(8),
            });
        return tenants;
    }
}
