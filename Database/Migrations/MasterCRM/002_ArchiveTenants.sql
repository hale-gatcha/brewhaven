/* =================================================================================================
   MasterCRM/002_ArchiveTenants.sql  —  run on the MasterCRM database only. Safe to re-run. No GO lines.
   The app also adds the columns automatically (TenantRepository.EnsureMasterSchema) the first time it reads MasterCRM.

   1. Tenants gets IsArchived / ArchivedAt / ArchivedBy / ArchiveReason. MasterCRM can't have a foreign key into a shop's own
      Users table (different database), so ArchivedBy holds a name ("Full Name (SHOPCODE)") instead of a user id.
   2. UQ_Tenants_Code becomes a filtered unique index (WHERE IsArchived = 0): a shop code can be reused after archiving.
   3. One archived sample tenant (TENANTZ) for the Super Admin's Archive page. It has no real database and is never connected
      to: archived tenants are hidden from the login screen and the API, and block every login of that shop.
   4. Verification queries.
   ================================================================================================= */

-- 1. Archive columns
IF COL_LENGTH('dbo.Tenants', 'IsArchived') IS NULL
    EXEC('ALTER TABLE dbo.Tenants ADD IsArchived BIT NOT NULL CONSTRAINT DF_Tenants_IsArchived DEFAULT 0,
          ArchivedAt DATETIME2 NULL, ArchivedBy NVARCHAR(150) NULL, ArchiveReason NVARCHAR(250) NULL');

-- 2. Filtered unique shop code + index
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Tenants_Code')
    EXEC('ALTER TABLE dbo.Tenants DROP CONSTRAINT UQ_Tenants_Code');
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Tenants_Code_Active')
    EXEC('CREATE UNIQUE INDEX UX_Tenants_Code_Active ON dbo.Tenants(TenantCode) WHERE IsArchived = 0');
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tenants_IsArchived')
    EXEC('CREATE INDEX IX_Tenants_IsArchived ON dbo.Tenants(IsArchived) INCLUDE (ArchivedAt)');

-- 3. Sample archived tenant
EXEC(N'
IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE TenantCode = N''TENANTZ'')
    INSERT INTO dbo.Tenants (TenantCode, ShopName, ServerName, DatabaseName, DbUser, DbPassword, IsActive,
                             IsArchived, ArchivedAt, ArchivedBy, ArchiveReason)
    VALUES (N''TENANTZ'', N''Tenant Z (closed)'', N''(none)'', N''(none)'', N''(none)'', N''(none)'', 0,
            1, DATEADD(DAY, -90, GETDATE()), N''System Super Admin (MASTER)'', N''Shop closed; the subscription was not renewed.'');
');

-- 4. Verification
EXEC(N'
-- Active vs archived tenants
SELECT SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) AS ActiveTenants, SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END) AS ArchivedTenants
FROM dbo.Tenants;
-- Archived tenants (what the Super Admin''s Archive page lists as type Tenant)
SELECT TenantId, TenantCode, ShopName, IsActive, ArchivedAt, ArchivedBy, ArchiveReason FROM dbo.Tenants WHERE IsArchived = 1 ORDER BY ArchivedAt DESC;
-- Should be empty: two ACTIVE tenants with the same code
SELECT TenantCode, COUNT(*) AS ActiveRows FROM dbo.Tenants WHERE IsArchived = 0 GROUP BY TenantCode HAVING COUNT(*) > 1;
-- Should be empty: archived tenants without an archive date, or active tenants that kept a stamp
SELECT TenantId, TenantCode, IsArchived, ArchivedAt FROM dbo.Tenants
WHERE (IsArchived = 1 AND ArchivedAt IS NULL) OR (IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL));
');
