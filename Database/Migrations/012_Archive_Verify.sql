/* =================================================================================================
   012_Archive_Verify.sql  —  read-only checks; run on EVERY tenant database after 012_Archive.sql (or one app login).
   Each result shows DB_NAME() so you can tell the shops apart. Sections 3-5 should all return NO rows.
   ================================================================================================= */

-- 1. Archived vs active rows per table (this shop)
SELECT DB_NAME() AS TenantDatabase, 'Subscriptions' AS TableName,
       SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END) AS Archived, SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) AS Active
FROM dbo.Subscriptions
UNION ALL SELECT DB_NAME(), 'Users',     SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END), SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) FROM dbo.Users
UNION ALL SELECT DB_NAME(), 'Branches',  SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END), SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) FROM dbo.Branches
UNION ALL SELECT DB_NAME(), 'Customers', SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END), SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) FROM dbo.Customers
UNION ALL SELECT DB_NAME(), 'Inventory', SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END), SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) FROM dbo.Inventory
UNION ALL SELECT DB_NAME(), 'Feedback',  SUM(CASE WHEN IsArchived = 1 THEN 1 ELSE 0 END), SUM(CASE WHEN IsArchived = 0 THEN 1 ELSE 0 END) FROM dbo.Feedback;

-- 2. What the Archive page reads (per type, and per branch for branch-scoped types)
SELECT DB_NAME() AS TenantDatabase, EntityType, COUNT(*) AS Archived, MIN(ArchivedAt) AS Oldest, MAX(ArchivedAt) AS Newest
FROM dbo.vw_ArchivedItems GROUP BY EntityType ORDER BY EntityType;
SELECT DB_NAME() AS TenantDatabase, EntityType, ISNULL(BranchName, '-') AS Branch, COUNT(*) AS Archived
FROM dbo.vw_ArchivedItems WHERE BranchId IS NOT NULL GROUP BY EntityType, BranchName ORDER BY EntityType, Branch;

-- 3. Active records that point at an archived parent (should be empty; fix by restoring the parent or archiving the child)
SELECT 'Active user in an archived branch' AS Problem, u.UserId AS Id, u.FullName AS Name, b.BranchName AS Parent
FROM dbo.Users u INNER JOIN dbo.Branches b ON b.BranchId = u.BranchId
WHERE u.IsArchived = 0 AND b.IsArchived = 1
UNION ALL
SELECT 'Active inventory item in an archived branch', i.InventoryId, i.ItemName, b.BranchName
FROM dbo.Inventory i INNER JOIN dbo.Branches b ON b.BranchId = i.BranchId
WHERE i.IsArchived = 0 AND b.IsArchived = 1
UNION ALL
SELECT 'Active feedback in an archived branch', f.FeedbackId, f.Subject, b.BranchName
FROM dbo.Feedback f INNER JOIN dbo.Branches b ON b.BranchId = f.BranchId
WHERE f.IsArchived = 0 AND b.IsArchived = 1
UNION ALL
SELECT 'Active branch managed by an archived user', b.BranchId, b.BranchName, m.FullName
FROM dbo.Branches b INNER JOIN dbo.Users m ON m.UserId = b.ManagerUserId
WHERE b.IsArchived = 0 AND m.IsArchived = 1;

-- 4. Archive stamp consistency (should be empty)
SELECT 'Archived without ArchivedAt' AS Problem, EntityType, EntityId, DisplayName
FROM dbo.vw_ArchivedItems WHERE ArchivedAt IS NULL
UNION ALL SELECT 'Active row still has an archive stamp', 'Subscription', SubscriptionId, Name FROM dbo.Subscriptions WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL)
UNION ALL SELECT 'Active row still has an archive stamp', 'User', UserId, FullName FROM dbo.Users WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL)
UNION ALL SELECT 'Active row still has an archive stamp', 'Branch', BranchId, BranchName FROM dbo.Branches WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL)
UNION ALL SELECT 'Active row still has an archive stamp', 'Customer', CustomerId, FullName FROM dbo.Customers WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL)
UNION ALL SELECT 'Active row still has an archive stamp', 'Inventory', InventoryId, ItemName FROM dbo.Inventory WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL)
UNION ALL SELECT 'Active row still has an archive stamp', 'Feedback', FeedbackId, Subject FROM dbo.Feedback WHERE IsArchived = 0 AND (ArchivedAt IS NOT NULL OR ArchivedBy IS NOT NULL OR ArchiveReason IS NOT NULL);

-- 5. Unique values among ACTIVE rows (should be empty; the filtered unique indexes enforce this)
SELECT 'Duplicate active username' AS Problem, Username AS Value, COUNT(*) AS Rows FROM dbo.Users WHERE IsArchived = 0 GROUP BY Username HAVING COUNT(*) > 1
UNION ALL SELECT 'Duplicate active user email', Email, COUNT(*) FROM dbo.Users WHERE IsArchived = 0 GROUP BY Email HAVING COUNT(*) > 1
UNION ALL SELECT 'Duplicate active branch name', BranchName, COUNT(*) FROM dbo.Branches WHERE IsArchived = 0 GROUP BY BranchName HAVING COUNT(*) > 1
UNION ALL SELECT 'Duplicate active customer email', Email, COUNT(*) FROM dbo.Customers WHERE IsArchived = 0 AND Email IS NOT NULL GROUP BY Email HAVING COUNT(*) > 1
UNION ALL SELECT 'Duplicate active plan name', Name, COUNT(*) FROM dbo.Subscriptions WHERE IsArchived = 0 GROUP BY Name HAVING COUNT(*) > 1
UNION ALL SELECT 'Duplicate active inventory item in a branch', CONCAT(ItemName, ' @ branch ', BranchId), COUNT(*) FROM dbo.Inventory WHERE IsArchived = 0 GROUP BY ItemName, BranchId HAVING COUNT(*) > 1;

-- 6. The filtered unique indexes, and proof no old UNIQUE constraint is left on the archivable columns
SELECT OBJECT_NAME(object_id) AS TableName, name AS IndexName, filter_definition
FROM sys.indexes WHERE is_unique = 1 AND has_filter = 1 AND OBJECT_NAME(object_id) IN ('Users', 'Branches', 'Customers')
ORDER BY TableName, IndexName;
SELECT OBJECT_NAME(kc.parent_object_id) AS TableName, c.name AS ColumnName, kc.name AS LeftoverUniqueConstraint
FROM sys.key_constraints kc
JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE kc.type = 'UQ' AND OBJECT_NAME(kc.parent_object_id) IN ('Users', 'Branches', 'Customers');   -- should be empty

-- 7. Archive / restore events in the ActivityLog (what the Super Admin's Activity Log shows)
SELECT TOP 50 a.CreatedAt, a.ActivityType, a.Description, ISNULL(u.FullName, '-') AS [User]
FROM dbo.ActivityLog a LEFT JOIN dbo.Users u ON u.UserId = a.UserId
WHERE a.ActivityType LIKE '%Archived' OR a.ActivityType LIKE '%Restored'
ORDER BY a.CreatedAt DESC;
