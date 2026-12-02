using Microsoft.Data.SqlClient;
using System.Data;

namespace BrewHaven.Infrastructure.Data;

/// <summary>
/// ADO.NET helpers and the multi-tenant connection logic.
/// MasterCRM (the shop directory) is configured once at start-up by the host app (WinForms: App.config; API: appsettings).
/// The current tenant is app-wide for the desktop app (<see cref="UseTenant"/>) or per request for the API (<see cref="BeginTenantScope"/>).
/// </summary>
public static class DbHelper
{
    private static string? masterConnectionString;
    private static Tenant? appTenant;
    private static readonly AsyncLocal<Tenant?> scopedTenant = new();

    /// <summary>Sets the MasterCRM connection string (call once at start-up).</summary>
    public static void ConfigureMaster(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("The MasterCRM connection string is missing. Check App.config (desktop) or appsettings (API).");
        masterConnectionString = connectionString;
    }

    public static string MasterConnectionString =>
        masterConnectionString ?? throw new InvalidOperationException("The MasterCRM connection string has not been configured.");

    public static SqlConnection CreateMasterConnection() => new(MasterConnectionString);

    /// <summary>The shop whose database every query runs against (API request scope first, then the desktop login).</summary>
    public static Tenant? CurrentTenant => scopedTenant.Value ?? appTenant;

    /// <summary>Desktop app: switches all data access to <paramref name="tenant"/>'s database (null = none selected).</summary>
    public static void UseTenant(Tenant? tenant)
    {
        appTenant = tenant;
    }

    /// <summary>API: uses <paramref name="tenant"/> for the current request only (dispose the result to end it).</summary>
    public static IDisposable BeginTenantScope(Tenant tenant)
    {
        Tenant? previous = scopedTenant.Value;
        scopedTenant.Value = tenant;
        return new Scope(() => scopedTenant.Value = previous);
    }

    private sealed class Scope(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }

    /// <summary>Builds the SQL Server connection string of a tenant database from its MasterCRM row.</summary>
    public static string BuildConnectionString(Tenant tenant) => new SqlConnectionStringBuilder
    {
        DataSource = tenant.ServerName,
        InitialCatalog = tenant.DatabaseName,
        UserID = tenant.DbUser,
        Password = tenant.DbPassword,
        Encrypt = true,
        TrustServerCertificate = true,
        MultipleActiveResultSets = true,
    }.ConnectionString;

    public static string ConnectionString =>
        CurrentTenant is Tenant t ? BuildConnectionString(t) : throw new InvalidOperationException("No shop is selected. Log in again.");

    public static SqlConnection CreateConnection() => new(ConnectionString);

    // ---- Small helpers for parameterized queries --------------------------------------------------

    /// <summary>Creates a typed parameter. Pass null for DBNull.</summary>
    public static SqlParameter P(string name, SqlDbType type, object? value, int size = 0)
    {
        var p = new SqlParameter(name, type) { Value = value ?? DBNull.Value };
        if (size != 0) p.Size = size;
        if (type == SqlDbType.Decimal) { p.Precision = 12; p.Scale = 2; }
        return p;
    }

    /// <summary>
    /// The parameters every archive UPDATE uses: @Id, @UserId (archived by), @Now (archived at) and @Reason (optional,
    /// trimmed, at most <see cref="ArchiveRules.ReasonMaxLength"/> characters).
    /// </summary>
    public static SqlParameter[] ArchiveParams(int id, int userId, string? reason) =>
    [
        P("@Id", SqlDbType.Int, id),
        P("@UserId", SqlDbType.Int, userId),
        P("@Now", SqlDbType.DateTime2, DateTime.Now),
        P("@Reason", SqlDbType.NVarChar, ArchiveRules.NormalizeReason(reason), ArchiveRules.ReasonMaxLength),
    ];

    /// <summary>Runs a SELECT and returns the rows.</summary>
    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    /// <summary>Runs a SELECT inside an open transaction and returns the rows.</summary>
    public static DataTable Query(SqlTransaction tx, string sql, params SqlParameter[] parameters)
    {
        using SqlCommand command = new(sql, tx.Connection, tx);
        command.Parameters.AddRange(parameters);
        using SqlDataReader reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    /// <summary>Runs a query and returns the first column of the first row (or null).</summary>
    public static object? Scalar(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        object? value;
        try { value = command.ExecuteScalar(); }
        catch (SqlException ex) { throw SqlErrors.Translate(ex); }
        return value is DBNull ? null : value;
    }

    public static object? Scalar(SqlTransaction tx, string sql, params SqlParameter[] parameters)
    {
        using SqlCommand command = new(sql, tx.Connection, tx);
        command.Parameters.AddRange(parameters);
        object? value = command.ExecuteScalar();
        return value is DBNull ? null : value;
    }

    /// <summary>Runs an INSERT / UPDATE / DELETE and returns the number of rows affected.</summary>
    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection connection = CreateConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        try { return command.ExecuteNonQuery(); }
        catch (SqlException ex) { throw SqlErrors.Translate(ex); }
    }

    public static int Execute(SqlTransaction tx, string sql, params SqlParameter[] parameters)
    {
        using SqlCommand command = new(sql, tx.Connection, tx);
        command.Parameters.AddRange(parameters);
        try { return command.ExecuteNonQuery(); }
        catch (SqlException ex) { throw SqlErrors.Translate(ex); }
    }

    // ---- Schema upgrades -------------------------------------------------------------------------

    /// <summary>
    /// Every column/table the newer screens rely on, added only when missing. The same script is in
    /// Migrations/003_ManagerStaff.sql. EXEC(...) is used so SQL Server doesn't reject the batch for
    /// referencing columns that don't exist yet.
    /// </summary>
    public const string SchemaUpgradeSql = """
        -- Users.ContactNumber (Super Admin / Admin: Manage Users)
        IF COL_LENGTH('dbo.Users', 'ContactNumber') IS NULL
            EXEC('ALTER TABLE dbo.Users ADD ContactNumber NVARCHAR(11) NULL');
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Users_Contact')
            EXEC('ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Contact CHECK (ContactNumber IS NULL OR (LEN(ContactNumber) = 11 AND ContactNumber NOT LIKE ''%[^0-9]%''))');

        -- Branches.ManagerUserId (Admin: Manage Branches)
        IF COL_LENGTH('dbo.Branches', 'ManagerUserId') IS NULL
            EXEC('ALTER TABLE dbo.Branches ADD ManagerUserId INT NULL');
        IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Branches_Manager')
            EXEC('ALTER TABLE dbo.Branches ADD CONSTRAINT FK_Branches_Manager FOREIGN KEY (ManagerUserId) REFERENCES dbo.Users(UserId)');

        -- Orders: 'Paid' status, table number, promotion applied
        IF COL_LENGTH('dbo.Orders', 'TableNumber') IS NULL
            EXEC('ALTER TABLE dbo.Orders ADD TableNumber INT NULL');
        IF COL_LENGTH('dbo.Orders', 'PromotionId') IS NULL
            EXEC('ALTER TABLE dbo.Orders ADD PromotionId INT NULL CONSTRAINT FK_Orders_Promotion REFERENCES dbo.Promotions(PromotionId)');
        IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Orders_Status' AND definition NOT LIKE '%Paid%')
        BEGIN
            EXEC('ALTER TABLE dbo.Orders DROP CONSTRAINT CK_Orders_Status');
            EXEC('ALTER TABLE dbo.Orders ADD CONSTRAINT CK_Orders_Status CHECK (Status IN (''Pending'', ''Paid'', ''Completed'', ''Cancelled''))');
        END

        -- OrderItems.Size (Regular / Large drinks)
        IF COL_LENGTH('dbo.OrderItems', 'Size') IS NULL
            EXEC('ALTER TABLE dbo.OrderItems ADD Size NVARCHAR(10) NULL');

        -- Payments: card / e-wallet details and cashier
        IF COL_LENGTH('dbo.Payments', 'CardType') IS NULL
            EXEC('ALTER TABLE dbo.Payments ADD CardType NVARCHAR(20) NULL, CardLast4 CHAR(4) NULL, Provider NVARCHAR(20) NULL,
                  ReferenceNumber NVARCHAR(50) NULL, ReceivedByUserId INT NULL');

        -- Promotions: discount type/value, points required, applicable branch
        IF COL_LENGTH('dbo.Promotions', 'DiscountType') IS NULL
            EXEC('ALTER TABLE dbo.Promotions ADD DiscountType NVARCHAR(10) NOT NULL CONSTRAINT DF_Promotions_DiscountType DEFAULT ''Percentage''
                  CONSTRAINT CK_Promotions_DiscountType CHECK (DiscountType IN (''Percentage'', ''Fixed''))');
        IF COL_LENGTH('dbo.Promotions', 'DiscountValue') IS NULL
        BEGIN
            EXEC('ALTER TABLE dbo.Promotions ADD DiscountValue DECIMAL(12,2) NULL');
            EXEC('UPDATE dbo.Promotions SET DiscountValue = DiscountPercent');
        END
        EXEC('UPDATE dbo.Promotions SET DiscountValue = DiscountPercent WHERE DiscountValue IS NULL');
        IF COL_LENGTH('dbo.Promotions', 'PointsRequired') IS NULL
            EXEC('ALTER TABLE dbo.Promotions ADD PointsRequired INT NULL');
        IF COL_LENGTH('dbo.Promotions', 'BranchId') IS NULL
            EXEC('ALTER TABLE dbo.Promotions ADD BranchId INT NULL CONSTRAINT FK_Promotions_Branch REFERENCES dbo.Branches(BranchId)');

        -- Inventory: unit, unit cost, supplier
        IF COL_LENGTH('dbo.Inventory', 'Unit') IS NULL
            EXEC('ALTER TABLE dbo.Inventory ADD Unit NVARCHAR(20) NULL, UnitCost DECIMAL(12,2) NULL, Supplier NVARCHAR(100) NULL');

        -- StockMovements: every Stock In / Stock Out (manual or from a sale)
        IF OBJECT_ID('dbo.StockMovements', 'U') IS NULL
            EXEC('CREATE TABLE dbo.StockMovements(
                    MovementId INT IDENTITY PRIMARY KEY,
                    InventoryId INT NOT NULL CONSTRAINT FK_StockMovements_Inventory REFERENCES dbo.Inventory(InventoryId) ON DELETE CASCADE,
                    MovementType NVARCHAR(3) NOT NULL CONSTRAINT CK_StockMovements_Type CHECK (MovementType IN (''In'', ''Out'')),
                    Quantity INT NOT NULL CONSTRAINT CK_StockMovements_Qty CHECK (Quantity > 0),
                    Reason NVARCHAR(200) NOT NULL,
                    MovementDate DATE NOT NULL,
                    UserId INT NULL CONSTRAINT FK_StockMovements_User REFERENCES dbo.Users(UserId),
                    OrderId INT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_StockMovements_CreatedAt DEFAULT SYSUTCDATETIME())');

        -- Customers: code, birthdate, notes, registration date; email unique only when filled in
        IF COL_LENGTH('dbo.Customers', 'CustomerCode') IS NULL
            EXEC('ALTER TABLE dbo.Customers ADD CustomerCode NVARCHAR(20) NULL, Birthdate DATE NULL, Notes NVARCHAR(500) NULL,
                  CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME()');
        EXEC('UPDATE dbo.Customers SET CustomerCode = ''BH-'' + RIGHT(''00000'' + CAST(CustomerId AS varchar(10)), 5) WHERE CustomerCode IS NULL');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Code')
            EXEC('CREATE UNIQUE INDEX UX_Customers_Code ON dbo.Customers(CustomerCode) WHERE CustomerCode IS NOT NULL');
        IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Customers_Email')
            EXEC('ALTER TABLE dbo.Customers DROP CONSTRAINT UQ_Customers_Email');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Email')
            EXEC('CREATE UNIQUE INDEX UX_Customers_Email ON dbo.Customers(Email) WHERE Email IS NOT NULL');

        -- RewardRedemptions: redemption code and who processed it
        IF COL_LENGTH('dbo.RewardRedemptions', 'RedemptionCode') IS NULL
            EXEC('ALTER TABLE dbo.RewardRedemptions ADD RedemptionCode NVARCHAR(20) NULL, ProcessedByUserId INT NULL');

        -- Feedback: Customer Concerns module (same as Migrations/007_CustomerConcerns.sql)
        IF COL_LENGTH('dbo.Feedback', 'Category') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD Category NVARCHAR(30) NOT NULL CONSTRAINT DF_Feedback_Category DEFAULT N''Other''');
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Feedback_Category')
            EXEC('ALTER TABLE dbo.Feedback ADD CONSTRAINT CK_Feedback_Category CHECK (Category IN
                  (N''Service'', N''Product Quality'', N''Cleanliness'', N''Price'', N''Wait Time'', N''Ambiance'', N''Staff Behavior'', N''Other''))');
        IF COL_LENGTH('dbo.Feedback', 'SubmittedVia') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD SubmittedVia NVARCHAR(20) NOT NULL CONSTRAINT DF_Feedback_SubmittedVia DEFAULT N''Walk-in''');
        IF COL_LENGTH('dbo.Feedback', 'GuestName') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD GuestName NVARCHAR(100) NULL, GuestContact NVARCHAR(11) NULL');
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Feedback_GuestContact')
            EXEC('ALTER TABLE dbo.Feedback ADD CONSTRAINT CK_Feedback_GuestContact CHECK
                  (GuestContact IS NULL OR (LEN(GuestContact) = 11 AND GuestContact NOT LIKE ''%[^0-9]%''))');
        IF COL_LENGTH('dbo.Feedback', 'InternalNotes') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD InternalNotes NVARCHAR(MAX) NULL');
        IF COL_LENGTH('dbo.Feedback', 'UpdatedBy') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD UpdatedBy INT NULL CONSTRAINT FK_Feedback_UpdatedBy REFERENCES dbo.Users(UserId), UpdatedAt DATETIME2 NULL');
        IF COL_LENGTH('dbo.Feedback', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD IsArchived BIT NOT NULL CONSTRAINT DF_Feedback_IsArchived DEFAULT 0');
        IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Feedback_RatingOnlyFeedback')
        BEGIN
            EXEC('UPDATE dbo.Feedback SET Rating = NULL WHERE Type <> N''Feedback'' AND Rating IS NOT NULL');
            EXEC('ALTER TABLE dbo.Feedback ADD CONSTRAINT CK_Feedback_RatingOnlyFeedback CHECK (Type = N''Feedback'' OR Rating IS NULL)');
        END
        -- Feedback.AssignedTo removed (same as Migrations/009_DropFeedbackAssignedTo.sql)
        IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Feedback_Assignee')
            EXEC('ALTER TABLE dbo.Feedback DROP CONSTRAINT FK_Feedback_Assignee');
        IF COL_LENGTH('dbo.Feedback', 'AssignedTo') IS NOT NULL
            EXEC('ALTER TABLE dbo.Feedback DROP COLUMN AssignedTo');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Feedback_Branch_Date')
            EXEC('CREATE INDEX IX_Feedback_Branch_Date ON dbo.Feedback(BranchId, DateSubmitted)
                  INCLUDE (Type, Category, Status, Rating, IsArchived, DateResolved)');

        -- Dashboards (same as Migrations/010_Dashboards.sql): ActivityLog, MenuItems.ImagePath, Branches.CreatedAt
        IF OBJECT_ID('dbo.ActivityLog', 'U') IS NULL
            EXEC('CREATE TABLE dbo.ActivityLog(
                    Id INT IDENTITY CONSTRAINT PK_ActivityLog PRIMARY KEY,
                    ActivityType NVARCHAR(40) NOT NULL,
                    Description NVARCHAR(300) NOT NULL,
                    UserId INT NULL CONSTRAINT FK_ActivityLog_User REFERENCES dbo.Users(UserId) ON DELETE SET NULL,
                    BranchId INT NULL CONSTRAINT FK_ActivityLog_Branch REFERENCES dbo.Branches(BranchId) ON DELETE SET NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ActivityLog_CreatedAt DEFAULT GETDATE())');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ActivityLog_CreatedAt')
            EXEC('CREATE INDEX IX_ActivityLog_CreatedAt ON dbo.ActivityLog(CreatedAt DESC) INCLUDE (ActivityType, UserId, BranchId)');
        IF COL_LENGTH('dbo.MenuItems', 'ImagePath') IS NULL
            EXEC('ALTER TABLE dbo.MenuItems ADD ImagePath NVARCHAR(260) NULL');
        IF COL_LENGTH('dbo.Branches', 'CreatedAt') IS NULL
            EXEC('ALTER TABLE dbo.Branches ADD CreatedAt DATETIME2 NULL CONSTRAINT DF_Branches_CreatedAt DEFAULT GETDATE()');

        -- Retention Actions (same as Migrations/011_RetentionActions.sql): CustomerActions, CustomerPromos, LoyaltyPointsHistory
        IF OBJECT_ID('dbo.CustomerActions', 'U') IS NULL
            EXEC('CREATE TABLE dbo.CustomerActions(
                    ActionId INT IDENTITY CONSTRAINT PK_CustomerActions PRIMARY KEY,
                    CustomerId INT NOT NULL CONSTRAINT FK_CustomerActions_Customer REFERENCES dbo.Customers(CustomerId),
                    BranchId INT NOT NULL CONSTRAINT FK_CustomerActions_Branch REFERENCES dbo.Branches(BranchId),
                    TriggerType NVARCHAR(30) NOT NULL CONSTRAINT DF_CustomerActions_TriggerType DEFAULT N''Inactive'',
                    TriggerDetail NVARCHAR(200) NOT NULL,
                    DaysInactive INT NOT NULL CONSTRAINT CK_CustomerActions_Days CHECK (DaysInactive >= 0),
                    LastOrderDate DATE NULL,
                    ActionType NVARCHAR(30) NOT NULL CONSTRAINT CK_CustomerActions_Type CHECK (ActionType IN
                        (N''Send Promo'', N''Give Bonus Points'', N''Personal Follow-up'', N''Birthday/Special Offer'', N''Other'')),
                    PromoId INT NULL CONSTRAINT FK_CustomerActions_Promo REFERENCES dbo.Promotions(PromotionId),
                    BonusPoints INT NULL CONSTRAINT CK_CustomerActions_Points CHECK (BonusPoints IS NULL OR BonusPoints BETWEEN 1 AND 500),
                    Reason NVARCHAR(1000) NOT NULL CONSTRAINT CK_CustomerActions_Reason CHECK (LEN(Reason) >= 15),
                    ActionDate DATETIME2 NOT NULL CONSTRAINT DF_CustomerActions_Date DEFAULT GETDATE(),
                    CreatedBy INT NOT NULL CONSTRAINT FK_CustomerActions_User REFERENCES dbo.Users(UserId),
                    CONSTRAINT CK_CustomerActions_PromoRequired CHECK (ActionType <> N''Send Promo'' OR PromoId IS NOT NULL),
                    CONSTRAINT CK_CustomerActions_PointsRequired CHECK (ActionType <> N''Give Bonus Points'' OR BonusPoints IS NOT NULL))');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CustomerActions_Customer')
            EXEC('CREATE INDEX IX_CustomerActions_Customer ON dbo.CustomerActions(CustomerId, ActionDate DESC)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CustomerActions_Branch')
            EXEC('CREATE INDEX IX_CustomerActions_Branch ON dbo.CustomerActions(BranchId, ActionDate DESC)');
        IF OBJECT_ID('dbo.CustomerPromos', 'U') IS NULL
            EXEC('CREATE TABLE dbo.CustomerPromos(
                    CustomerPromoId INT IDENTITY CONSTRAINT PK_CustomerPromos PRIMARY KEY,
                    CustomerId INT NOT NULL CONSTRAINT FK_CustomerPromos_Customer REFERENCES dbo.Customers(CustomerId),
                    PromotionId INT NOT NULL CONSTRAINT FK_CustomerPromos_Promo REFERENCES dbo.Promotions(PromotionId),
                    ActionId INT NULL CONSTRAINT FK_CustomerPromos_Action REFERENCES dbo.CustomerActions(ActionId),
                    OfferedAt DATETIME2 NOT NULL CONSTRAINT DF_CustomerPromos_OfferedAt DEFAULT GETDATE(),
                    OfferedBy INT NOT NULL CONSTRAINT FK_CustomerPromos_User REFERENCES dbo.Users(UserId))');
        IF OBJECT_ID('dbo.LoyaltyPointsHistory', 'U') IS NULL
            EXEC('CREATE TABLE dbo.LoyaltyPointsHistory(
                    HistoryId INT IDENTITY CONSTRAINT PK_LoyaltyPointsHistory PRIMARY KEY,
                    CustomerId INT NOT NULL CONSTRAINT FK_LoyaltyPointsHistory_Customer REFERENCES dbo.Customers(CustomerId),
                    PointsChange INT NOT NULL,
                    BalanceAfter INT NOT NULL,
                    Source NVARCHAR(40) NOT NULL,
                    Description NVARCHAR(300) NULL,
                    ActionId INT NULL CONSTRAINT FK_LoyaltyPointsHistory_Action REFERENCES dbo.CustomerActions(ActionId),
                    CreatedBy INT NULL CONSTRAINT FK_LoyaltyPointsHistory_User REFERENCES dbo.Users(UserId),
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_LoyaltyPointsHistory_CreatedAt DEFAULT GETDATE())');
        """;

    // Tenant databases already checked in this run (by database name), so each one is upgraded at most once.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> schemaChecked = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Applies <see cref="SchemaUpgradeSql"/> once per tenant database per app run. Safe to call repeatedly; it only changes
    /// the database when something is missing.
    /// </summary>
    public static void EnsureSchema()
    {
        string key = CurrentTenant?.DatabaseName ?? "";
        if (schemaChecked.ContainsKey(key)) return;
        Execute(SchemaUpgradeSql);
        Execute(ArchiveSchema.Sql);   // archive columns, filtered unique indexes, vw_ArchivedItems
        schemaChecked[key] = true;
    }

    /// <summary>Kept for the pages written before EnsureSchema covered everything.</summary>
    public static void EnsureUserContactColumn() => EnsureSchema();

    public static void TestConnection()
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
    }
}
