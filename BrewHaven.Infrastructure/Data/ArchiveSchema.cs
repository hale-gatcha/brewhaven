namespace BrewHaven.Infrastructure.Data;

/// <summary>
/// Archive (soft delete) columns, filtered unique indexes and the vw_ArchivedItems view for a tenant database.
/// Applied by <see cref="DbHelper.EnsureSchema"/> (once per database per run) and kept in sync with
/// Database/Migrations/012_Archive.sql. Every statement only runs when something is missing, so it is safe to re-run.
/// Table and constraint names are fixed text (no user input reaches this SQL).
/// </summary>
internal static class ArchiveSchema
{
    public const string Sql = """
        -- 1. Archive columns. Feedback already has IsArchived (reused), so only the stamp columns are added there.
        IF COL_LENGTH('dbo.Subscriptions', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Subscriptions ADD IsArchived BIT NOT NULL CONSTRAINT DF_Subscriptions_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL CONSTRAINT FK_Subscriptions_ArchivedBy REFERENCES dbo.Users(UserId),
                  ArchiveReason NVARCHAR(250) NULL');
        IF COL_LENGTH('dbo.Users', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Users ADD IsArchived BIT NOT NULL CONSTRAINT DF_Users_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL CONSTRAINT FK_Users_ArchivedBy REFERENCES dbo.Users(UserId),
                  ArchiveReason NVARCHAR(250) NULL');
        IF COL_LENGTH('dbo.Branches', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Branches ADD IsArchived BIT NOT NULL CONSTRAINT DF_Branches_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL CONSTRAINT FK_Branches_ArchivedBy REFERENCES dbo.Users(UserId),
                  ArchiveReason NVARCHAR(250) NULL');
        IF COL_LENGTH('dbo.Customers', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Customers ADD IsArchived BIT NOT NULL CONSTRAINT DF_Customers_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL CONSTRAINT FK_Customers_ArchivedBy REFERENCES dbo.Users(UserId),
                  ArchiveReason NVARCHAR(250) NULL');
        IF COL_LENGTH('dbo.Inventory', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Inventory ADD IsArchived BIT NOT NULL CONSTRAINT DF_Inventory_IsArchived DEFAULT 0,
                  ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL CONSTRAINT FK_Inventory_ArchivedBy REFERENCES dbo.Users(UserId),
                  ArchiveReason NVARCHAR(250) NULL');
        IF COL_LENGTH('dbo.Feedback', 'IsArchived') IS NULL
            EXEC('ALTER TABLE dbo.Feedback ADD IsArchived BIT NOT NULL CONSTRAINT DF_Feedback_IsArchived DEFAULT 0');
        IF COL_LENGTH('dbo.Feedback', 'ArchivedAt') IS NULL
        BEGIN
            EXEC('ALTER TABLE dbo.Feedback ADD ArchivedAt DATETIME2 NULL,
                  ArchivedBy INT NULL CONSTRAINT FK_Feedback_ArchivedBy REFERENCES dbo.Users(UserId), ArchiveReason NVARCHAR(250) NULL');
            -- Entries archived before this upgrade: use the last update as the archive stamp.
            EXEC('UPDATE dbo.Feedback SET ArchivedAt = COALESCE(UpdatedAt, DateSubmitted), ArchivedBy = UpdatedBy
                  WHERE IsArchived = 1 AND ArchivedAt IS NULL');
        END

        -- 2. Unique rules ignore archived rows: replace the (auto-named) UNIQUE constraints with filtered unique indexes.
        DECLARE @drop NVARCHAR(400);
        SET @drop = NULL;
        SELECT @drop = N'ALTER TABLE dbo.Branches DROP CONSTRAINT ' + QUOTENAME(kc.name)
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.type = 'UQ' AND kc.parent_object_id = OBJECT_ID('dbo.Branches') AND c.name = 'BranchName';
        IF @drop IS NOT NULL EXEC(@drop);

        SET @drop = NULL;
        SELECT @drop = N'ALTER TABLE dbo.Users DROP CONSTRAINT ' + QUOTENAME(kc.name)
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.type = 'UQ' AND kc.parent_object_id = OBJECT_ID('dbo.Users') AND c.name = 'Username';
        IF @drop IS NOT NULL EXEC(@drop);

        SET @drop = NULL;
        SELECT @drop = N'ALTER TABLE dbo.Users DROP CONSTRAINT ' + QUOTENAME(kc.name)
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.type = 'UQ' AND kc.parent_object_id = OBJECT_ID('dbo.Users') AND c.name = 'Email';
        IF @drop IS NOT NULL EXEC(@drop);

        IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Customers_Email')
            EXEC('ALTER TABLE dbo.Customers DROP CONSTRAINT UQ_Customers_Email');
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Email' AND ISNULL(filter_definition, '') NOT LIKE '%IsArchived%')
            EXEC('DROP INDEX UX_Customers_Email ON dbo.Customers');
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Code' AND ISNULL(filter_definition, '') NOT LIKE '%IsArchived%')
            EXEC('DROP INDEX UX_Customers_Code ON dbo.Customers');

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Branches_Name_Active')
            EXEC('CREATE UNIQUE INDEX UX_Branches_Name_Active ON dbo.Branches(BranchName) WHERE IsArchived = 0');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Users_Username_Active')
            EXEC('CREATE UNIQUE INDEX UX_Users_Username_Active ON dbo.Users(Username) WHERE IsArchived = 0');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Users_Email_Active')
            EXEC('CREATE UNIQUE INDEX UX_Users_Email_Active ON dbo.Users(Email) WHERE IsArchived = 0');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Email')
            EXEC('CREATE UNIQUE INDEX UX_Customers_Email ON dbo.Customers(Email) WHERE Email IS NOT NULL AND IsArchived = 0');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Customers_Code')
            EXEC('CREATE UNIQUE INDEX UX_Customers_Code ON dbo.Customers(CustomerCode) WHERE CustomerCode IS NOT NULL AND IsArchived = 0');

        -- 3. Indexes for the "active only" filters and the Archive page.
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Subscriptions_IsArchived')
            EXEC('CREATE INDEX IX_Subscriptions_IsArchived ON dbo.Subscriptions(IsArchived) INCLUDE (ArchivedAt)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Users_IsArchived')
            EXEC('CREATE INDEX IX_Users_IsArchived ON dbo.Users(IsArchived, BranchId) INCLUDE (ArchivedAt)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Branches_IsArchived')
            EXEC('CREATE INDEX IX_Branches_IsArchived ON dbo.Branches(IsArchived) INCLUDE (ArchivedAt)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Customers_IsArchived')
            EXEC('CREATE INDEX IX_Customers_IsArchived ON dbo.Customers(IsArchived) INCLUDE (ArchivedAt)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Inventory_Branch_IsArchived')
            EXEC('CREATE INDEX IX_Inventory_Branch_IsArchived ON dbo.Inventory(BranchId, IsArchived) INCLUDE (ArchivedAt)');
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Feedback_IsArchived')
            EXEC('CREATE INDEX IX_Feedback_IsArchived ON dbo.Feedback(IsArchived, BranchId) INCLUDE (ArchivedAt)');

        -- 4. One view over every archivable table (the Archive page reads only this view).
        --    Display joins (branch name, archived-by name) don't filter by IsArchived on purpose.
        EXEC('CREATE OR ALTER VIEW dbo.vw_ArchivedItems AS
            SELECT N''Subscription'' AS EntityType, s.SubscriptionId AS EntityId,
                   s.Name + N'' ('' + FORMAT(s.MonthlyPrice, ''N2'') + N'' / month)'' AS DisplayName,
                   CAST(NULL AS NVARCHAR(30)) AS SubType, CAST(NULL AS INT) AS BranchId, CAST(NULL AS NVARCHAR(100)) AS BranchName,
                   s.ArchivedAt, s.ArchivedBy, ab.FullName AS ArchivedByName, s.ArchiveReason
            FROM dbo.Subscriptions s LEFT JOIN dbo.Users ab ON ab.UserId = s.ArchivedBy
            WHERE s.IsArchived = 1
            UNION ALL
            SELECT N''User'', u.UserId, u.FullName + N'' (@'' + u.Username + N'', '' + r.RoleName + N'')'',
                   r.RoleName, u.BranchId, b.BranchName, u.ArchivedAt, u.ArchivedBy, ab.FullName, u.ArchiveReason
            FROM dbo.Users u
            INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
            LEFT JOIN dbo.Branches b ON b.BranchId = u.BranchId
            LEFT JOIN dbo.Users ab ON ab.UserId = u.ArchivedBy
            WHERE u.IsArchived = 1
            UNION ALL
            SELECT N''Branch'', br.BranchId, br.BranchName + ISNULL(N'' - '' + br.Address, N''''),
                   NULL, br.BranchId, br.BranchName, br.ArchivedAt, br.ArchivedBy, ab.FullName, br.ArchiveReason
            FROM dbo.Branches br LEFT JOIN dbo.Users ab ON ab.UserId = br.ArchivedBy
            WHERE br.IsArchived = 1
            UNION ALL
            SELECT N''Customer'', c.CustomerId, c.FullName + ISNULL(N'' ('' + c.ContactNumber + N'')'', N''''),
                   c.CustomerCode, NULL, NULL, c.ArchivedAt, c.ArchivedBy, ab.FullName, c.ArchiveReason
            FROM dbo.Customers c LEFT JOIN dbo.Users ab ON ab.UserId = c.ArchivedBy
            WHERE c.IsArchived = 1
            UNION ALL
            SELECT N''Feedback'', f.FeedbackId, f.Type + N'': '' + f.Subject,
                   f.Type, f.BranchId, b.BranchName, f.ArchivedAt, f.ArchivedBy, ab.FullName, f.ArchiveReason
            FROM dbo.Feedback f
            INNER JOIN dbo.Branches b ON b.BranchId = f.BranchId
            LEFT JOIN dbo.Users ab ON ab.UserId = f.ArchivedBy
            WHERE f.IsArchived = 1
            UNION ALL
            SELECT N''Inventory'', i.InventoryId,
                   i.ItemName + N'' ('' + CAST(i.Quantity AS NVARCHAR(12)) + ISNULL(N'' '' + i.Unit, N'''') + N'' on hand)'',
                   i.Category, i.BranchId, b.BranchName, i.ArchivedAt, i.ArchivedBy, ab.FullName, i.ArchiveReason
            FROM dbo.Inventory i
            INNER JOIN dbo.Branches b ON b.BranchId = i.BranchId
            LEFT JOIN dbo.Users ab ON ab.UserId = i.ArchivedBy
            WHERE i.IsArchived = 1');
        """;
}
