/* =================================================================================================
   010_Dashboards.sql  —  run on EVERY tenant database. Safe to re-run. No GO lines: paste it as one block.
   The app also applies steps 1-3 automatically on login (DbHelper.SchemaUpgradeSql); step 4 (sample data) is only here.

   1. ActivityLog table (Super Admin dashboard: Recent Activities, bell, Activity Log page)
   2. MenuItems.ImagePath (Manager dashboard: Top Menu thumbnails; NULL = coloured circle with the item's initial)
   3. Branches.CreatedAt (Super Admin "Branches" card trend; existing branches stay NULL = "existed before this month")
   4. 15 sample ActivityLog rows over the last 30 days (only when ActivityLog is empty)

   Where the app writes ActivityLog rows (ActivityLogger, BrewHaven.Infrastructure/Logging/ActivityLogger.cs):
     WinForms/Services/UserService.cs          Save (insert/update), Delete      -> UserCreated / UserUpdated / UserDeleted
     WinForms/Services/BranchService.cs        Save (insert/update), Delete      -> BranchCreated / BranchUpdated / BranchDeleted
     WinForms/Services/SubscriptionService.cs  Save (insert/update), Delete      -> SubscriptionCreated / SubscriptionRenewed
                                                                                    (end date moved later) / SubscriptionUpdated / SubscriptionDeleted
     WinForms/Forms/Auth/ChangePasswordDialog  password changed                  -> UserUpdated
     WinForms/Services/AuthService.cs          Login (only if ActivityLogger.LogLogins = true) -> Login
   ================================================================================================= */

-- 1. ActivityLog. UserId / BranchId become NULL when the user or branch is removed, so logging never blocks a delete.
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

-- 2. MenuItems.ImagePath: a full path, or a path relative to the app folder (e.g. Assets\Menu\latte.jpg).
IF COL_LENGTH('dbo.MenuItems', 'ImagePath') IS NULL
    EXEC('ALTER TABLE dbo.MenuItems ADD ImagePath NVARCHAR(260) NULL');

-- 3. Branches.CreatedAt: new branches get GETDATE(); existing rows stay NULL.
IF COL_LENGTH('dbo.Branches', 'CreatedAt') IS NULL
    EXEC('ALTER TABLE dbo.Branches ADD CreatedAt DATETIME2 NULL CONSTRAINT DF_Branches_CreatedAt DEFAULT GETDATE()');

-- 4. Sample activities (skipped when the table already has rows).
IF NOT EXISTS (SELECT 1 FROM dbo.ActivityLog)
BEGIN
    DECLARE @SuperAdmin INT = (SELECT TOP 1 u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                               WHERE r.RoleName = 'Super Admin' ORDER BY u.UserId);
    DECLARE @Admin INT = (SELECT TOP 1 u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
                          WHERE r.RoleName = 'Admin' ORDER BY u.UserId);
    SET @Admin = ISNULL(@Admin, @SuperAdmin);
    DECLARE @B1 INT = (SELECT MIN(BranchId) FROM dbo.Branches);
    DECLARE @B2 INT = (SELECT MAX(BranchId) FROM dbo.Branches);

    INSERT INTO dbo.ActivityLog (ActivityType, Description, UserId, BranchId, CreatedAt) VALUES
    (N'SubscriptionCreated', N'New subscription plan: Standard',                    @SuperAdmin, NULL, DATEADD(MINUTE, 30, DATEADD(DAY, -29, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'BranchCreated',       N'New branch added: Main Branch',                      @SuperAdmin, @B1,  DATEADD(HOUR,   9, DATEADD(DAY, -28, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserCreated',         N'New user registered: Store Manager (@manager)',      @SuperAdmin, @B1,  DATEADD(HOUR,  10, DATEADD(DAY, -27, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserCreated',         N'New user registered: Walk-In Staff (@staff)',        @Admin,      @B1,  DATEADD(HOUR,  11, DATEADD(DAY, -25, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'BranchCreated',       N'New branch added: Mall Branch',                      @SuperAdmin, @B2,  DATEADD(HOUR,  14, DATEADD(DAY, -22, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserCreated',         N'New user registered: Mall Branch Manager',           @Admin,      @B2,  DATEADD(HOUR,  15, DATEADD(DAY, -20, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'SubscriptionUpdated', N'Subscription updated: Standard',                     @SuperAdmin, NULL, DATEADD(HOUR,  13, DATEADD(DAY, -18, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'BranchUpdated',       N'Branch updated: Mall Branch',                        @Admin,      @B2,  DATEADD(HOUR,  16, DATEADD(DAY, -15, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserUpdated',         N'User updated: Walk-In Staff (@staff)',               @Admin,      @B1,  DATEADD(HOUR,   9, DATEADD(DAY, -12, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'SubscriptionRenewed', N'Subscription renewed: Standard (until Dec 31, 2027)', @SuperAdmin, NULL, DATEADD(HOUR,  10, DATEADD(DAY, -10, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserCreated',         N'New user registered: Weekend Staff',                 @Admin,      @B2,  DATEADD(HOUR,  11, DATEADD(DAY,  -7, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserDeleted',         N'User removed: Temporary Staff (Staff)',              @Admin,      NULL, DATEADD(HOUR,  17, DATEADD(DAY,  -5, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'SubscriptionCreated', N'New subscription plan: Premium',                     @SuperAdmin, NULL, DATEADD(HOUR,  10, DATEADD(DAY,  -3, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'UserCreated',         N'New user registered: Morning Barista',               @Admin,      @B1,  DATEADD(HOUR,  15, DATEADD(DAY,  -1, CAST(CAST(GETDATE() AS date) AS datetime2)))),
    (N'SubscriptionRenewed', N'Subscription renewed: Premium (until Jan 31, 2027)',  @SuperAdmin, NULL, DATEADD(MINUTE, -45, GETDATE()));
END
