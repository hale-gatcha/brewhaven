/* =================================================================================================
   Dashboard_Queries.sql  —  every card, chart, list and bell query of the four dashboards, exactly as
   DashboardRepository runs them. Paste the whole file as one block to check the numbers against the app.

   Parameters (the app fills them in; here they are computed the same way):
     @BranchId   NULL = all branches (Super Admin, Admin); the user's BranchId for Manager / Staff
     @CurFrom/@CurTo, @PrevFrom/@PrevTo   half-open ranges [From, To)
       Super Admin sales: this month so far vs the same number of days of last month
       Manager:           this week (Mon) so far vs the same days of last week
       Staff:             today vs yesterday
   Users.CreatedAt and Customers.CreatedAt are stored in UTC (SYSUTCDATETIME); the app converts those ranges to UTC.
   Here SYSUTCDATETIME() - SYSDATETIME() gives the same offset.
   Paid orders = Status IN ('Completed', 'Paid'). Archived concerns (Feedback.IsArchived = 1) are left out.
   ================================================================================================= */

DECLARE @BranchId INT = NULL;          -- e.g. 1 to see what the Manager / Staff of branch 1 sees
DECLARE @UserId INT = (SELECT TOP 1 UserId FROM Users ORDER BY UserId);   -- Staff "orders you processed today"
DECLARE @Top INT = 5;

DECLARE @Now DATETIME2 = SYSDATETIME();
DECLARE @Today DATETIME2 = CAST(CAST(@Now AS date) AS datetime2);
DECLARE @Tomorrow DATETIME2 = DATEADD(DAY, 1, @Today);
DECLARE @UtcOffsetMin INT = DATEDIFF(MINUTE, SYSDATETIME(), SYSUTCDATETIME());

-- Month to date (Super Admin)
DECLARE @MonthStart DATETIME2 = DATEFROMPARTS(YEAR(@Now), MONTH(@Now), 1);
DECLARE @LastMonthStart DATETIME2 = DATEADD(MONTH, -1, @MonthStart);
DECLARE @LastMonthTo DATETIME2 = DATEADD(DAY, DATEDIFF(DAY, @MonthStart, @Tomorrow), @LastMonthStart);
IF @LastMonthTo > @MonthStart SET @LastMonthTo = @MonthStart;
DECLARE @MonthStartUtc DATETIME2 = DATEADD(MINUTE, @UtcOffsetMin, @MonthStart);

-- Week to date (Manager): Monday first, whatever SET DATEFIRST is (1900-01-01 was a Monday)
DECLARE @WeekStart DATETIME2 = DATEADD(DAY, -(DATEDIFF(DAY, '19000101', @Today) % 7), @Today);
DECLARE @LastWeekStart DATETIME2 = DATEADD(DAY, -7, @WeekStart);
DECLARE @LastWeekTo DATETIME2 = DATEADD(DAY, -7, @Tomorrow);

-- =================================================================================================
-- SUPER ADMIN (all branches)
-- =================================================================================================

-- Card: Total Users (active now vs active users that existed at the start of the month)
SELECT 'SA Total Users' AS Widget, COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt < @MonthStartUtc THEN 1 ELSE 0 END), 0) AS Prev
FROM Users WHERE IsActive = 1;

-- Card: Branches (active now vs at the start of the month; NULL CreatedAt = older branch)
SELECT 'SA Branches' AS Widget, COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt IS NULL OR CreatedAt < @MonthStart THEN 1 ELSE 0 END), 0) AS Prev
FROM Branches WHERE IsActive = 1;

-- Card: Total Sales this month (₱) vs the same days of last month
SELECT 'SA Total Sales' AS Widget,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @MonthStart AND o.OrderDate < @Tomorrow THEN o.Total END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @LastMonthStart AND o.OrderDate < @LastMonthTo THEN o.Total END), 0) AS Prev
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND ((o.OrderDate >= @MonthStart AND o.OrderDate < @Tomorrow) OR (o.OrderDate >= @LastMonthStart AND o.OrderDate < @LastMonthTo));

-- Card: Feedback (all concern types: total now vs total at the start of the month, plus Open count)
SELECT 'SA Feedback' AS Widget, COUNT(*) AS Cur,
       ISNULL(SUM(CASE WHEN f.DateSubmitted < @MonthStart THEN 1 ELSE 0 END), 0) AS Prev,
       ISNULL(SUM(CASE WHEN f.Status = 'Open' THEN 1 ELSE 0 END), 0) AS OpenCount
FROM Feedback f
WHERE f.IsArchived = 0 AND (@BranchId IS NULL OR f.BranchId = @BranchId);

-- Chart: Sales Overview, Mon-Sun (DayIndex 0 = Monday), this month vs last month (same days)
SELECT 'SA Sales Overview' AS Widget, DATEDIFF(DAY, '19000101', o.OrderDate) % 7 AS DayIndex,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @MonthStart AND o.OrderDate < @Tomorrow THEN o.Total END), 0) AS ThisMonth,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @LastMonthStart AND o.OrderDate < @LastMonthTo THEN o.Total END), 0) AS LastMonth
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND ((o.OrderDate >= @MonthStart AND o.OrderDate < @Tomorrow) OR (o.OrderDate >= @LastMonthStart AND o.OrderDate < @LastMonthTo))
GROUP BY DATEDIFF(DAY, '19000101', o.OrderDate) % 7
ORDER BY DayIndex;

-- List: Recent Activities
SELECT TOP (@Top) 'SA Recent Activities' AS Widget, a.Id, a.ActivityType, a.Description, u.FullName AS UserName, b.BranchName, a.CreatedAt
FROM ActivityLog a
LEFT JOIN Users u ON u.UserId = a.UserId
LEFT JOIN Branches b ON b.BranchId = a.BranchId
ORDER BY a.CreatedAt DESC, a.Id DESC;

-- Bell: today's activities (TotalCount = badge)
SELECT TOP (8) 'SA Bell' AS Widget, a.Id, a.ActivityType, a.Description, u.FullName AS UserName, b.BranchName, a.CreatedAt, COUNT(*) OVER () AS TotalCount
FROM ActivityLog a
LEFT JOIN Users u ON u.UserId = a.UserId
LEFT JOIN Branches b ON b.BranchId = a.BranchId
WHERE a.CreatedAt >= @Today AND a.CreatedAt < @Tomorrow
ORDER BY a.CreatedAt DESC, a.Id DESC;

-- Page: Activity Log (last 30 days)
SELECT TOP (2000) 'Activity Log' AS Widget, a.Id, a.CreatedAt AS [Date], a.ActivityType AS Activity, a.Description,
       ISNULL(u.FullName, '-') AS [User], ISNULL(b.BranchName, '-') AS Branch
FROM ActivityLog a
LEFT JOIN Users u ON u.UserId = a.UserId
LEFT JOIN Branches b ON b.BranchId = a.BranchId
WHERE a.CreatedAt >= DATEADD(DAY, -30, @Today) AND a.CreatedAt < @Tomorrow
ORDER BY a.CreatedAt DESC, a.Id DESC;

-- =================================================================================================
-- ADMIN (all branches)
-- =================================================================================================

-- Card: Total Customers (active now vs at the start of the month)
SELECT 'AD Total Customers' AS Widget, COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt < @MonthStartUtc THEN 1 ELSE 0 END), 0) AS Prev
FROM Customers WHERE IsActive = 1;

-- Cards: Complaints / Inquiries / Feedback (one query per Type in the app; grouped here)
SELECT 'AD ' + t.Type AS Widget, COUNT(f.FeedbackId) AS Cur,
       ISNULL(SUM(CASE WHEN f.DateSubmitted < @MonthStart THEN 1 ELSE 0 END), 0) AS Prev,
       ISNULL(SUM(CASE WHEN f.Status = 'Open' THEN 1 ELSE 0 END), 0) AS OpenCount
FROM (VALUES (N'Complaint'), (N'Inquiry'), (N'Feedback')) t(Type)
LEFT JOIN Feedback f ON f.Type = t.Type AND f.IsArchived = 0 AND (@BranchId IS NULL OR f.BranchId = @BranchId)
GROUP BY t.Type;

-- Chart: Customer Feedback donut (Feedback-type ratings: 4-5 Positive, 3 Neutral, 1-2 Negative)
SELECT 'AD Sentiment' AS Widget,
       ISNULL(SUM(CASE WHEN f.Rating >= 4 THEN 1 ELSE 0 END), 0) AS Positive,
       ISNULL(SUM(CASE WHEN f.Rating = 3 THEN 1 ELSE 0 END), 0) AS Neutral,
       ISNULL(SUM(CASE WHEN f.Rating <= 2 THEN 1 ELSE 0 END), 0) AS Negative
FROM Feedback f
WHERE f.Type = 'Feedback' AND f.Rating IS NOT NULL AND f.IsArchived = 0 AND (@BranchId IS NULL OR f.BranchId = @BranchId);

-- List: Recent Complaints
SELECT TOP (@Top) 'AD Recent Complaints' AS Widget, f.FeedbackId, f.Type, f.Subject, f.Status, b.BranchName, f.DateSubmitted
FROM Feedback f INNER JOIN Branches b ON b.BranchId = f.BranchId
WHERE f.IsArchived = 0 AND f.Type = N'Complaint' AND (@BranchId IS NULL OR f.BranchId = @BranchId)
ORDER BY f.DateSubmitted DESC, f.FeedbackId DESC;

-- Bell: Open complaints and inquiries
SELECT TOP (8) 'AD Bell' AS Widget, f.FeedbackId, f.Type, f.Subject, f.Status, b.BranchName, f.DateSubmitted, COUNT(*) OVER () AS TotalCount
FROM Feedback f INNER JOIN Branches b ON b.BranchId = f.BranchId
WHERE f.IsArchived = 0 AND f.Status = 'Open' AND f.Type IN ('Complaint', 'Inquiry') AND (@BranchId IS NULL OR f.BranchId = @BranchId)
ORDER BY f.DateSubmitted DESC, f.FeedbackId DESC;

-- =================================================================================================
-- MANAGER (own branch: set @BranchId above)
-- =================================================================================================

-- Card: Total Sales this week vs the same days of last week
SELECT 'MG Total Sales' AS Widget,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @WeekStart AND o.OrderDate < @Tomorrow THEN o.Total END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @LastWeekStart AND o.OrderDate < @LastWeekTo THEN o.Total END), 0) AS Prev
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND ((o.OrderDate >= @WeekStart AND o.OrderDate < @Tomorrow) OR (o.OrderDate >= @LastWeekStart AND o.OrderDate < @LastWeekTo));

-- Card: Total Orders this week vs the same days of last week
SELECT 'MG Total Orders' AS Widget,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @WeekStart AND o.OrderDate < @Tomorrow THEN 1 ELSE 0 END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @LastWeekStart AND o.OrderDate < @LastWeekTo THEN 1 ELSE 0 END), 0) AS Prev
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND ((o.OrderDate >= @WeekStart AND o.OrderDate < @Tomorrow) OR (o.OrderDate >= @LastWeekStart AND o.OrderDate < @LastWeekTo));

-- Card: Inventory Low now vs a week ago (quantity a week ago = now - Stock In + Stock Out since then)
SELECT 'MG Inventory Low' AS Widget, ISNULL(SUM(x.LowNow), 0) AS Cur, ISNULL(SUM(x.LowBefore), 0) AS Prev
FROM (
    SELECT CASE WHEN i.Quantity <= i.ReorderLevel THEN 1 ELSE 0 END AS LowNow,
           CASE WHEN i.Quantity - ISNULL(m.NetChange, 0) <= i.ReorderLevel
                 AND NOT EXISTS (SELECT 1 FROM StockMovements s WHERE s.InventoryId = i.InventoryId
                                 AND s.Reason = 'Starting stock' AND s.MovementDate >= CAST(DATEADD(DAY, -7, @Today) AS date))
                THEN 1 ELSE 0 END AS LowBefore
    FROM Inventory i
    OUTER APPLY (SELECT SUM(CASE WHEN sm.MovementType = 'In' THEN sm.Quantity ELSE -sm.Quantity END) AS NetChange
                 FROM StockMovements sm WHERE sm.InventoryId = i.InventoryId AND sm.MovementDate >= CAST(DATEADD(DAY, -7, @Today) AS date)) m
    WHERE (@BranchId IS NULL OR i.BranchId = @BranchId)
) x;

-- Card: Active Promos today vs a week ago (promos for this branch or for all branches)
SELECT 'MG Active Promos' AS Widget,
       ISNULL(SUM(CASE WHEN CAST(@Today AS date) BETWEEN p.StartDate AND p.EndDate THEN 1 ELSE 0 END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN CAST(DATEADD(DAY, -7, @Today) AS date) BETWEEN p.StartDate AND p.EndDate THEN 1 ELSE 0 END), 0) AS Prev
FROM Promotions p
WHERE p.IsActive = 1 AND (@BranchId IS NULL OR p.BranchId IS NULL OR p.BranchId = @BranchId);

-- Chart: Sales Trend, Mon-Sun, this week vs last week (whole weeks; the app hides days after today)
SELECT 'MG Sales Trend' AS Widget, DATEDIFF(DAY, '19000101', o.OrderDate) % 7 AS DayIndex,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @WeekStart AND o.OrderDate < DATEADD(DAY, 7, @WeekStart) THEN o.Total END), 0) AS ThisWeek,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @LastWeekStart AND o.OrderDate < @WeekStart THEN o.Total END), 0) AS LastWeek
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND o.OrderDate >= @LastWeekStart AND o.OrderDate < DATEADD(DAY, 7, @WeekStart)
GROUP BY DATEDIFF(DAY, '19000101', o.OrderDate) % 7
ORDER BY DayIndex;

-- List: Top Menu this week
SELECT TOP (@Top) 'MG Top Menu' AS Widget, m.MenuItemId, m.ItemName, m.ImagePath, SUM(oi.Quantity) AS QuantitySold, SUM(oi.LineTotal) AS Revenue
FROM OrderItems oi
INNER JOIN Orders o ON o.OrderId = oi.OrderId
INNER JOIN MenuItems m ON m.MenuItemId = oi.MenuItemId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @WeekStart AND o.OrderDate < @Tomorrow
  AND (@BranchId IS NULL OR o.BranchId = @BranchId)
GROUP BY m.MenuItemId, m.ItemName, m.ImagePath
ORDER BY QuantitySold DESC, Revenue DESC;

-- Bell: low-stock items
SELECT TOP (8) 'MG Bell' AS Widget, i.InventoryId, i.ItemName, i.Quantity, i.ReorderLevel, i.Unit, COUNT(*) OVER () AS TotalCount
FROM Inventory i
WHERE i.Quantity <= i.ReorderLevel AND (@BranchId IS NULL OR i.BranchId = @BranchId)
ORDER BY i.Quantity - i.ReorderLevel, i.ItemName;

-- =================================================================================================
-- STAFF (own branch, today vs yesterday)
-- =================================================================================================

-- Card: Today's Orders
SELECT 'ST Today''s Orders' AS Widget,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @Today AND o.OrderDate < @Tomorrow THEN 1 ELSE 0 END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN o.OrderDate >= DATEADD(DAY, -1, @Today) AND o.OrderDate < @Today THEN 1 ELSE 0 END), 0) AS Prev
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND o.OrderDate >= DATEADD(DAY, -1, @Today) AND o.OrderDate < @Tomorrow;

-- Card: Total Sales today
SELECT 'ST Total Sales' AS Widget,
       ISNULL(SUM(CASE WHEN o.OrderDate >= @Today AND o.OrderDate < @Tomorrow THEN o.Total END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN o.OrderDate >= DATEADD(DAY, -1, @Today) AND o.OrderDate < @Today THEN o.Total END), 0) AS Prev
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND (@BranchId IS NULL OR o.BranchId = @BranchId)
  AND o.OrderDate >= DATEADD(DAY, -1, @Today) AND o.OrderDate < @Tomorrow;

-- Card: Customers Registered Today (shop-wide: Customers has no BranchId; CreatedAt is UTC)
SELECT 'ST Customers Today' AS Widget,
       ISNULL(SUM(CASE WHEN c.CreatedAt >= DATEADD(MINUTE, @UtcOffsetMin, @Today) AND c.CreatedAt < DATEADD(MINUTE, @UtcOffsetMin, @Tomorrow) THEN 1 ELSE 0 END), 0) AS Cur,
       ISNULL(SUM(CASE WHEN c.CreatedAt >= DATEADD(MINUTE, @UtcOffsetMin, DATEADD(DAY, -1, @Today)) AND c.CreatedAt < DATEADD(MINUTE, @UtcOffsetMin, @Today) THEN 1 ELSE 0 END), 0) AS Prev
FROM Customers c
WHERE c.CreatedAt >= DATEADD(MINUTE, @UtcOffsetMin, DATEADD(DAY, -1, @Today)) AND c.CreatedAt < DATEADD(MINUTE, @UtcOffsetMin, @Tomorrow);

-- List: Recent Orders today (#ORD-0001 = OrderId)
SELECT TOP (@Top) 'ST Recent Orders' AS Widget, o.OrderId, o.OrderDate, o.OrderType, o.Total, ISNULL(c.FullName, 'Walk-In') AS CustomerName
FROM Orders o LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @Today AND o.OrderDate < @Tomorrow
  AND (@BranchId IS NULL OR o.BranchId = @BranchId)
ORDER BY o.OrderDate DESC, o.OrderId DESC;

-- Card text: Orders you processed today
SELECT 'ST Orders By Me' AS Widget, COUNT(*) AS OrdersToday FROM Orders o
WHERE o.StaffUserId = @UserId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @Today AND o.OrderDate < @Tomorrow;
