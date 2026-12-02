/* =================================================================================================
   012_Archive.sql  —  run on EVERY tenant database (one per shop). Safe to re-run. No GO lines: paste it as one block.
   Needs the earlier migrations (003 + 007 + 010) or one login with the app.
   The app applies sections 1-4 automatically on login (BrewHaven.Infrastructure/Data/ArchiveSchema.cs); section 5 is only here.

   Every Remove / Delete in the app is now ARCHIVE (soft delete) with RESTORE on the new Archive page.

   1. Archive columns     IsArchived BIT NOT NULL DEFAULT 0, ArchivedAt DATETIME2 NULL, ArchivedBy INT NULL (FK Users),
                          ArchiveReason NVARCHAR(250) NULL on Subscriptions, Users, Branches, Customers, Inventory and Feedback
                          (Feedback.IsArchived already existed and is reused; entries archived before get a stamp from UpdatedAt).
                          Financial / audit tables are NOT archivable: Orders, OrderItems, Payments, RewardRedemptions,
                          StockMovements, CustomerActions, ActivityLog.
   2. Unique rules        The UNIQUE constraints on Branches.BranchName, Users.Username, Users.Email and the unique indexes on
                          Customers.Email / CustomerCode become FILTERED unique indexes (WHERE IsArchived = 0), so a name can be
                          reused after archiving. Each shop has its own database, so "per tenant" is automatic (no TenantId column).
   3. Indexes             on IsArchived (and BranchId where the pages filter by branch).
   4. vw_ArchivedItems    UNION ALL of every archivable table: EntityType, EntityId, DisplayName, SubType, BranchId, BranchName,
                          ArchivedAt, ArchivedBy, ArchivedByName, ArchiveReason. (No TenantId: the tenant is the database itself;
                          the app adds the Tenant column when the Super Admin reads several shops.)
   5. Sample data         per shop: 2 archived customers, 1 archived inventory item, 1 archived feedback entry, 1 archived Staff
                          user (in the archived branch, so its restore is blocked until the branch is restored), plus Super Admin
                          samples: an archived subscription plan, an archived branch and an archived Admin account.
                          Archived tenants live in MasterCRM: see Migrations/MasterCRM/002_ArchiveTenants.sql.

   Permissions: this app has no Permissions table; the sidebar and access rules are in code. The "Archive" page is given to
   Super Admin, Admin and Manager (not Staff) by ArchiveRules.VisibleTo, and ArchiveRepository enforces it on every call.

   Verification queries: Migrations/012_Archive_Verify.sql (read-only, run after this script).
   ================================================================================================= */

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

-- 5. Sample archived records (skipped when they already exist). In EXEC so the batch compiles before the columns exist.
EXEC(N'
DECLARE @SuperAdmin INT, @Admin INT, @Manager INT, @Staff INT, @Branch INT, @AdminRole INT, @StaffRole INT, @Hash NVARCHAR(512);

SELECT TOP 1 @SuperAdmin = u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
WHERE r.RoleName = N''Super Admin'' AND u.IsArchived = 0 ORDER BY u.UserId;
SELECT TOP 1 @Admin = u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
WHERE r.RoleName = N''Admin'' AND u.IsArchived = 0 ORDER BY u.UserId;
SELECT TOP 1 @Manager = u.UserId, @Branch = u.BranchId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
WHERE r.RoleName = N''Manager'' AND u.IsArchived = 0 AND u.BranchId IS NOT NULL ORDER BY u.UserId;
SELECT TOP 1 @Staff = u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
WHERE r.RoleName = N''Staff'' AND u.IsArchived = 0 ORDER BY u.UserId;
SELECT @AdminRole = RoleId FROM dbo.Roles WHERE RoleName = N''Admin'';
SELECT @StaffRole = RoleId FROM dbo.Roles WHERE RoleName = N''Staff'';
IF @Branch IS NULL SELECT TOP 1 @Branch = BranchId FROM dbo.Branches WHERE IsArchived = 0 ORDER BY BranchId;

SET @Admin = COALESCE(@Admin, @SuperAdmin);
SET @SuperAdmin = COALESCE(@SuperAdmin, @Admin);
SET @Manager = COALESCE(@Manager, @Admin);
SET @Staff = COALESCE(@Staff, @Manager);
-- Archived sample accounts reuse a seeded Staff password, so they can sign in again once restored.
SELECT @Hash = PasswordHash FROM dbo.Users WHERE UserId = @Staff;

IF @SuperAdmin IS NULL OR @Branch IS NULL OR @Hash IS NULL OR @AdminRole IS NULL OR @StaffRole IS NULL
BEGIN
    RAISERROR(N''Sample archive data skipped: this database needs at least one Super Admin or Admin, a Staff or Manager account and a branch.'', 10, 1);
    RETURN;
END

-- Super Admin / Admin: an archived branch (closed kiosk)
IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE BranchName = N''Old Downtown Kiosk'' AND IsArchived = 1)
    INSERT INTO dbo.Branches (BranchName, Address, ContactNumber, IsActive, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (N''Old Downtown Kiosk'', N''12 Rizal St., Downtown'', N''09170000099'', 0,
            1, DATEADD(DAY, -45, GETDATE()), @Admin, N''Lease ended and the kiosk closed for good.'');
DECLARE @OldBranch INT = (SELECT TOP 1 BranchId FROM dbo.Branches WHERE BranchName = N''Old Downtown Kiosk'' AND IsArchived = 1 ORDER BY BranchId DESC);

-- Super Admin / Admin: an archived subscription plan
IF NOT EXISTS (SELECT 1 FROM dbo.Subscriptions WHERE Name = N''Legacy Starter Plan'' AND IsArchived = 1)
    INSERT INTO dbo.Subscriptions (Name, TermsAndConditions, MonthlyPrice, StartsAt, EndsAt, IsActive, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (N''Legacy Starter Plan'',
            N''1. Billed monthly in advance.'' + CHAR(13) + CHAR(10) + N''2. Covers one branch only.'' + CHAR(13) + CHAR(10) + N''3. Replaced by the Standard plan.'',
            499.00, DATEADD(YEAR, -2, CAST(GETDATE() AS date)), DATEADD(MONTH, -3, CAST(GETDATE() AS date)), 0,
            1, DATEADD(DAY, -60, GETDATE()), @SuperAdmin, N''Plan retired; every shop moved to the Standard plan.'');

-- Super Admin only: an archived Admin account (Admins only see Manager / Staff accounts)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N''former.admin'')
    INSERT INTO dbo.Users (RoleId, BranchId, Username, FullName, Email, ContactNumber, PasswordHash, IsActive, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (@AdminRole, NULL, N''former.admin'', N''Teresa Bautista'', N''former.admin@brewhaven.local'', N''09175550101'', @Hash, 1,
            1, DATEADD(DAY, -30, GETDATE()), @SuperAdmin, N''Resigned; account kept for the audit history.'');

-- Admin / Super Admin: an archived Staff account in the archived branch (restore it after the branch)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N''archived.staff'')
    INSERT INTO dbo.Users (RoleId, BranchId, Username, FullName, Email, ContactNumber, PasswordHash, IsActive, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (@StaffRole, @OldBranch, N''archived.staff'', N''Paolo Reyes'', N''archived.staff@brewhaven.local'', N''09175550102'', @Hash, 1,
            1, DATEADD(DAY, -44, GETDATE()), @Admin, N''Kiosk closed; contract ended.'');

-- Manager: two archived customers
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE FullName = N''Ramon Villanueva'' AND IsArchived = 1)
BEGIN
    INSERT INTO dbo.Customers (FullName, ContactNumber, Email, LoyaltyPoints, IsActive, Notes, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (N''Ramon Villanueva'', N''09179990001'', NULL, 35, 1, N''Registered twice at the counter.'',
            1, DATEADD(DAY, -12, GETDATE()), @Staff, N''Duplicate of an existing customer record.'');
    UPDATE dbo.Customers SET CustomerCode = N''BH-'' + RIGHT(N''00000'' + CAST(CustomerId AS NVARCHAR(10)), 5) WHERE CustomerId = SCOPE_IDENTITY();
END
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE FullName = N''Liza Mercado'' AND IsArchived = 1)
BEGIN
    INSERT INTO dbo.Customers (FullName, ContactNumber, Email, LoyaltyPoints, IsActive, Notes, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (N''Liza Mercado'', N''09179990002'', N''liza.mercado@example.com'', 120, 1, NULL,
            1, DATEADD(DAY, -5, GETDATE()), @Staff, N''Customer moved abroad and asked us to stop keeping their details.'');
    UPDATE dbo.Customers SET CustomerCode = N''BH-'' + RIGHT(N''00000'' + CAST(CustomerId AS NVARCHAR(10)), 5) WHERE CustomerId = SCOPE_IDENTITY();
END

-- Manager: an archived inventory item at the Manager''s branch
IF NOT EXISTS (SELECT 1 FROM dbo.Inventory WHERE ItemName = N''Hazelnut Syrup (Old Supplier)'' AND IsArchived = 1)
    INSERT INTO dbo.Inventory (BranchId, MenuItemId, ItemName, Category, Quantity, ReorderLevel, Unit, UnitCost, Supplier,
                               IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (@Branch, NULL, N''Hazelnut Syrup (Old Supplier)'', N''Syrups'', 0, 2, N''bottle'', 320.00, N''SweetDrops Trading'',
            1, DATEADD(DAY, -20, GETDATE()), @Manager, N''Supplier discontinued this product.'');

-- Admin: an archived customer concern (logged twice)
IF NOT EXISTS (SELECT 1 FROM dbo.Feedback WHERE Subject = N''Asked for the Wi-Fi password (logged twice)'' AND IsArchived = 1)
    INSERT INTO dbo.Feedback (CustomerId, BranchId, SubmittedByUserId, Type, Category, Subject, Message, Rating, DateSubmitted,
                              Status, ResolutionNotes, DateResolved, SubmittedVia, IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (NULL, @Branch, @Staff, N''Inquiry'', N''Service'', N''Asked for the Wi-Fi password (logged twice)'',
            N''A walk-in guest asked for the Wi-Fi password at the counter. The same inquiry was logged twice.'', NULL,
            DATEADD(DAY, -15, GETDATE()), N''Closed'', N''Password given at the counter.'', DATEADD(DAY, -15, GETDATE()), N''Walk-in'',
            1, DATEADD(DAY, -14, GETDATE()), @Admin, N''Duplicate entry; the same inquiry was logged twice.'');
');
