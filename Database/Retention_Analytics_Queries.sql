/* =================================================================================================
   Retention_Analytics_Queries.sql  —  the exact queries behind Retention Actions, the 6 Analytics graphs and the KPI
   drill-downs (same SQL as CustomerActionsRepository, AnalyticsRepository and DrillDownRepository). Paste as one block.

   Parameters (the app fills them in):
     @BranchId    Manager: their own branch (always). Admin: NULL = all branches, or one branch.
     @DateFrom / @DateTo   the Analytics filter (inclusive days); the queries use [@From, @To) with @To = @DateTo + 1 day
     @Days        "Inactive for (days)" on Retention Actions (default 30)
   Paid orders = Status IN ('Completed', 'Paid'). Weeks start on Monday whatever SET DATEFIRST is (1900-01-01 was a Monday).
   ================================================================================================= */

DECLARE @BranchId INT = (SELECT TOP 1 u.BranchId FROM Users u INNER JOIN Roles r ON r.RoleId = u.RoleId
                         WHERE r.RoleName = 'Manager' AND u.BranchId IS NOT NULL ORDER BY u.UserId);   -- set NULL for Admin "All branches"
DECLARE @Days INT = 30;
DECLARE @DateFrom DATE = DATEADD(DAY, -29, CAST(GETDATE() AS date)), @DateTo DATE = CAST(GETDATE() AS date);
DECLARE @From DATETIME2 = @DateFrom, @To DATETIME2 = DATEADD(DAY, 1, CAST(@DateTo AS datetime2));
DECLARE @Today DATE = CAST(GETDATE() AS date), @Now DATETIME2 = SYSDATETIME();

-- =================================================================================================
-- RETENTION ACTIONS (Manager, own branch)
-- =================================================================================================

-- At-risk customers: at least one paid order at this branch, and the latest paid order anywhere is @Days+ days old.
-- Includes the last action taken per customer (date + type, or NULL = "None").
WITH Stats AS (
    SELECT o.CustomerId, MAX(o.OrderDate) AS LastOrderDate, COUNT(*) AS TotalOrders, SUM(o.Total) AS TotalSpent,
           MAX(CASE WHEN o.BranchId = @BranchId THEN 1 ELSE 0 END) AS OrderedHere
    FROM Orders o
    WHERE o.CustomerId IS NOT NULL AND o.Status IN ('Completed', 'Paid')
    GROUP BY o.CustomerId
), AtRisk AS (
    SELECT s.*, DATEDIFF(DAY, CAST(s.LastOrderDate AS date), @Today) AS DaysInactive
    FROM Stats s INNER JOIN Customers c ON c.CustomerId = s.CustomerId
    WHERE s.OrderedHere = 1 AND c.IsActive = 1 AND DATEDIFF(DAY, CAST(s.LastOrderDate AS date), @Today) >= @Days
)
SELECT 'At-Risk' AS Query, c.CustomerId, ISNULL(c.CustomerCode, '') AS CustomerCode, c.FullName, c.ContactNumber, c.Email,
       r.LastOrderDate, r.DaysInactive, r.TotalOrders, r.TotalSpent, c.LoyaltyPoints,
       la.ActionDate AS LastActionDate, la.ActionType AS LastActionType
FROM AtRisk r
INNER JOIN Customers c ON c.CustomerId = r.CustomerId
OUTER APPLY (SELECT TOP 1 a.ActionDate, a.ActionType FROM CustomerActions a
             WHERE a.CustomerId = c.CustomerId ORDER BY a.ActionDate DESC, a.ActionId DESC) la
ORDER BY r.DaysInactive DESC, c.FullName;

-- Last action per customer (all customers that have one)
SELECT 'Last Action' AS Query, x.CustomerId, c.FullName, x.ActionDate, x.ActionType
FROM (SELECT a.*, ROW_NUMBER() OVER (PARTITION BY a.CustomerId ORDER BY a.ActionDate DESC, a.ActionId DESC) AS rn
      FROM CustomerActions a WHERE a.BranchId = @BranchId) x
INNER JOIN Customers c ON c.CustomerId = x.CustomerId
WHERE x.rn = 1
ORDER BY x.ActionDate DESC;

-- Action history with the computed Outcome:
--   Returned    = a paid order after the action date
--   Pending     = no order yet and fewer than 30 days have passed
--   No Response = 30 days have passed with no order
SELECT 'History' AS Query, a.ActionId, a.ActionDate AS [Date], c.FullName AS Customer, a.TriggerDetail AS [Trigger], a.ActionType AS [Action Type],
       CASE WHEN a.PromoId IS NOT NULL THEN p.PromotionName
            WHEN a.BonusPoints IS NOT NULL THEN CAST(a.BonusPoints AS nvarchar(10)) + N' points' ELSE N'-' END AS [Promo / Points],
       a.Reason, u.FullName AS [Created By],
       CASE WHEN fo.FirstOrderAfter IS NOT NULL THEN N'Returned'
            WHEN DATEDIFF(DAY, a.ActionDate, @Now) < 30 THEN N'Pending'
            ELSE N'No Response' END AS Outcome,
       fo.FirstOrderAfter AS [Returned On]
FROM CustomerActions a
INNER JOIN Customers c ON c.CustomerId = a.CustomerId
INNER JOIN Users u ON u.UserId = a.CreatedBy
LEFT JOIN Promotions p ON p.PromotionId = a.PromoId
OUTER APPLY (SELECT MIN(o.OrderDate) AS FirstOrderAfter FROM Orders o
             WHERE o.CustomerId = a.CustomerId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate > a.ActionDate) fo
WHERE a.BranchId = @BranchId
ORDER BY a.ActionDate DESC, a.ActionId DESC;

-- Summary + Retention Success Rate = Returned / (Returned + No Response)   (Pending is not decided yet)
WITH Outcomes AS (
    SELECT CASE WHEN EXISTS (SELECT 1 FROM Orders o WHERE o.CustomerId = a.CustomerId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate > a.ActionDate)
                     THEN N'Returned'
                WHEN DATEDIFF(DAY, a.ActionDate, @Now) < 30 THEN N'Pending' ELSE N'No Response' END AS Outcome
    FROM CustomerActions a WHERE a.BranchId = @BranchId
)
SELECT 'Success Rate' AS Query, COUNT(*) AS TotalActions,
       SUM(CASE WHEN Outcome = N'Returned' THEN 1 ELSE 0 END) AS Returned,
       SUM(CASE WHEN Outcome = N'Pending' THEN 1 ELSE 0 END) AS Pending,
       SUM(CASE WHEN Outcome = N'No Response' THEN 1 ELSE 0 END) AS NoResponse,
       CAST(100.0 * SUM(CASE WHEN Outcome = N'Returned' THEN 1 ELSE 0 END)
            / NULLIF(SUM(CASE WHEN Outcome IN (N'Returned', N'No Response') THEN 1 ELSE 0 END), 0) AS DECIMAL(5,1)) AS SuccessRatePercent
FROM Outcomes;

-- =================================================================================================
-- ANALYTICS: THE 6 GRAPHS (Insight data comes from the same rows)
-- =================================================================================================

-- 1. Sales Trend per day (Weekly: DATEADD(DAY, -(DATEDIFF(DAY,'19000101',OrderDate) % 7), CAST(OrderDate AS date));
--    Monthly: DATEFROMPARTS(YEAR(OrderDate), MONTH(OrderDate), 1)). The previous period is the same length right before @From.
--    Insight: total vs previous total (%), and the best bucket.
SELECT 'G1 Sales Trend' AS Query, CAST(CAST(o.OrderDate AS date) AS datetime2) AS Bucket, SUM(o.Total) AS Sales, COUNT(*) AS Orders
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
GROUP BY CAST(CAST(o.OrderDate AS date) AS datetime2)
ORDER BY Bucket;
SELECT 'G1 Previous Period Total' AS Query, ISNULL(SUM(o.Total), 0) AS Sales
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= DATEADD(DAY, -DATEDIFF(DAY, @From, @To), @From) AND o.OrderDate < @From
  AND (@BranchId IS NULL OR o.BranchId = @BranchId);

-- 2. Top-Selling Menu Items (top 10 by quantity). Insight: top item, quantity, share of all items sold.
SELECT TOP (10) 'G2 Top Items' AS Query, m.MenuItemId, m.ItemName, SUM(oi.Quantity) AS Qty, SUM(oi.LineTotal) AS Revenue
FROM OrderItems oi
INNER JOIN Orders o ON o.OrderId = oi.OrderId
INNER JOIN MenuItems m ON m.MenuItemId = oi.MenuItemId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
GROUP BY m.MenuItemId, m.ItemName
ORDER BY Qty DESC, Revenue DESC;
SELECT 'G2 Total Items Sold' AS Query, ISNULL(SUM(oi.Quantity), 0) AS Qty
FROM OrderItems oi INNER JOIN Orders o ON o.OrderId = oi.OrderId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId);

-- 3a. (Admin) Sales by Branch. Insight: top branch and its share; lowest branch.
SELECT 'G3a Sales by Branch' AS Query, b.BranchId, b.BranchName, ISNULL(SUM(o.Total), 0) AS Sales, COUNT(o.OrderId) AS Orders
FROM Branches b
LEFT JOIN Orders o ON o.BranchId = b.BranchId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To
WHERE (b.IsActive = 1 OR o.OrderId IS NOT NULL)
GROUP BY b.BranchId, b.BranchName
ORDER BY Sales DESC, b.BranchName;

-- 3b. (Manager) Sales by Hour of Day. Insight: peak hour (most orders) and quietest hour.
SELECT 'G3b Sales by Hour' AS Query, DATEPART(HOUR, o.OrderDate) AS Hr, COUNT(*) AS Orders, SUM(o.Total) AS Sales
FROM Orders o
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
GROUP BY DATEPART(HOUR, o.OrderDate)
ORDER BY Hr;

-- 4. Feedback Sentiment (Feedback-type ratings: 4-5 Positive, 3 Neutral, 1-2 Negative). Insight: Positive %, negatives.
SELECT 'G4 Sentiment' AS Query,
       ISNULL(SUM(CASE WHEN f.Rating >= 4 THEN 1 ELSE 0 END), 0) AS Positive,
       ISNULL(SUM(CASE WHEN f.Rating = 3 THEN 1 ELSE 0 END), 0) AS Neutral,
       ISNULL(SUM(CASE WHEN f.Rating <= 2 THEN 1 ELSE 0 END), 0) AS Negative
FROM Feedback f
WHERE f.Type = 'Feedback' AND f.Rating IS NOT NULL AND f.IsArchived = 0
  AND f.DateSubmitted >= @From AND f.DateSubmitted < @To AND (@BranchId IS NULL OR f.BranchId = @BranchId);

-- 5. Complaints per Category, highest first. Insight: top category and its share.
SELECT 'G5 Complaints by Category' AS Query, f.Category, COUNT(*) AS Complaints
FROM Feedback f
WHERE f.Type = 'Complaint' AND f.IsArchived = 0
  AND f.DateSubmitted >= @From AND f.DateSubmitted < @To AND (@BranchId IS NULL OR f.BranchId = @BranchId)
GROUP BY f.Category
ORDER BY Complaints DESC, f.Category;

-- 6. Customer Retention per week (monthly: DATEFROMPARTS(...)): customers with a paid order in the bucket,
--    New = first paid order ever falls in the bucket, Returning = had a paid order before the bucket. Walk-ins aren't counted.
WITH Visits AS (
    SELECT DISTINCT o.CustomerId, CAST(DATEADD(DAY, -(DATEDIFF(DAY, '19000101', o.OrderDate) % 7), CAST(o.OrderDate AS date)) AS datetime2) AS Bucket
    FROM Orders o
    WHERE o.CustomerId IS NOT NULL AND o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To
      AND (@BranchId IS NULL OR o.BranchId = @BranchId)
), Firsts AS (
    SELECT o.CustomerId, MIN(o.OrderDate) AS FirstOrder FROM Orders o
    WHERE o.CustomerId IS NOT NULL AND o.Status IN ('Completed', 'Paid') GROUP BY o.CustomerId
)
SELECT 'G6 Retention (weekly)' AS Query, v.Bucket AS WeekStart,
       SUM(CASE WHEN fi.FirstOrder >= v.Bucket THEN 1 ELSE 0 END) AS NewCustomers,
       SUM(CASE WHEN fi.FirstOrder < v.Bucket THEN 1 ELSE 0 END) AS Returning
FROM Visits v INNER JOIN Firsts fi ON fi.CustomerId = v.CustomerId
GROUP BY v.Bucket
ORDER BY v.Bucket;

-- =================================================================================================
-- KPI DRILL-DOWNS (what opens when a card or chart element is clicked)
-- =================================================================================================
-- Super Admin "Branches"
SELECT 'DD SA Branches' AS Query, b.BranchName AS Branch, ISNULL(b.Address, '-') AS Address, ISNULL(m.FullName, '-') AS Manager,
       (SELECT COUNT(*) FROM Users u WHERE u.BranchId = b.BranchId AND u.IsActive = 1) AS [Active Users],
       CASE WHEN b.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
FROM Branches b LEFT JOIN Users m ON m.UserId = b.ManagerUserId ORDER BY b.IsActive DESC, b.BranchName;
-- Super Admin "Total Sales": by day and branch (this month)
SELECT 'DD SA Sales by Branch/Day' AS Query, CAST(o.OrderDate AS date) AS [Date], b.BranchName AS Branch, COUNT(*) AS Orders, SUM(o.Total) AS Sales
FROM Orders o INNER JOIN Branches b ON b.BranchId = o.BranchId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= DATEFROMPARTS(YEAR(@Today), MONTH(@Today), 1) AND o.OrderDate < DATEADD(DAY, 1, CAST(@Today AS datetime2))
GROUP BY CAST(o.OrderDate AS date), b.BranchName ORDER BY [Date] DESC, Sales DESC;
-- Super Admin "Feedback" / Admin donut slice / Analytics sentiment & complaint category (filters are optional)
SELECT 'DD Concerns' AS Query, f.DateSubmitted AS [Date], b.BranchName AS Branch, f.Type, f.Category, f.Subject, f.Rating, f.Status
FROM Feedback f INNER JOIN Branches b ON b.BranchId = f.BranchId
WHERE f.IsArchived = 0 ORDER BY f.DateSubmitted DESC;
-- Admin "Total Customers"
SELECT 'DD AD Customers' AS Query, ISNULL(c.CustomerCode, '-') AS Code, c.FullName AS Customer, ISNULL(c.ContactNumber, '-') AS Contact, c.LoyaltyPoints AS Points,
       (SELECT COUNT(*) FROM Orders o WHERE o.CustomerId = c.CustomerId AND o.Status IN ('Completed', 'Paid')) AS Orders
FROM Customers c WHERE c.IsActive = 1 ORDER BY c.FullName;
-- Manager "Total Orders" (this week) / Staff "Today's Orders" (today) / chart points (weekday / hour / branch / item filters)
SELECT 'DD Orders' AS Query, o.OrderId AS [Order #], o.OrderDate AS [Date], b.BranchName AS Branch, ISNULL(c.FullName, 'Walk-In') AS Customer,
       o.OrderType AS [Type], u.FullName AS Staff,
       (SELECT TOP 1 p.Method FROM Payments p WHERE p.OrderId = o.OrderId ORDER BY p.PaidAt DESC) AS Payment, o.Total
FROM Orders o
INNER JOIN Branches b ON b.BranchId = o.BranchId INNER JOIN Users u ON u.UserId = o.StaffUserId LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= DATEADD(DAY, -(DATEDIFF(DAY, '19000101', @Today) % 7), CAST(@Today AS datetime2))
  AND o.OrderDate < DATEADD(DAY, 1, CAST(@Today AS datetime2)) AND (@BranchId IS NULL OR o.BranchId = @BranchId)
ORDER BY o.OrderDate DESC;
-- Staff "Total Sales": today's payments by method
SELECT 'DD ST Payments by Method' AS Query, p.Method, COUNT(*) AS Payments, SUM(o.Total) AS Amount
FROM Payments p INNER JOIN Orders o ON o.OrderId = p.OrderId
WHERE o.Status IN ('Completed', 'Paid') AND p.PaidAt >= CAST(@Today AS datetime2) AND p.PaidAt < DATEADD(DAY, 1, CAST(@Today AS datetime2))
  AND o.BranchId = @BranchId
GROUP BY p.Method ORDER BY Amount DESC;
-- Manager "At-Risk Customers" card = COUNT(*) of the At-Risk query above with @Days = 30.

-- =================================================================================================
-- SANITY CHECKS (each should return 0 rows / matching totals)
-- =================================================================================================
SELECT 'Check: action without a 15+ character reason' AS [Check], COUNT(*) AS Problems FROM CustomerActions WHERE LEN(LTRIM(RTRIM(Reason))) < 15;
SELECT 'Check: bonus-points action without points' AS [Check], COUNT(*) AS Problems FROM CustomerActions WHERE ActionType = N'Give Bonus Points' AND BonusPoints IS NULL;
SELECT 'Check: send-promo action without a promo' AS [Check], COUNT(*) AS Problems FROM CustomerActions WHERE ActionType = N'Send Promo' AND PromoId IS NULL;
SELECT 'Check: bonus action without a points history row' AS [Check], COUNT(*) AS Problems
FROM CustomerActions a WHERE a.BonusPoints IS NOT NULL AND NOT EXISTS (SELECT 1 FROM LoyaltyPointsHistory h WHERE h.ActionId = a.ActionId);
SELECT 'Check: promo action without a CustomerPromos row' AS [Check], COUNT(*) AS Problems
FROM CustomerActions a WHERE a.PromoId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM CustomerPromos cp WHERE cp.ActionId = a.ActionId);
SELECT 'Check: order total <> sum of its lines' AS [Check], COUNT(*) AS Problems
FROM Orders o WHERE o.Status IN ('Completed', 'Paid') AND o.Subtotal <> (SELECT ISNULL(SUM(oi.LineTotal), 0) FROM OrderItems oi WHERE oi.OrderId = o.OrderId);
-- Graph totals match the Orders table for the same filter:
SELECT 'Check: Sales Trend total = Orders total' AS [Check],
       (SELECT ISNULL(SUM(o.Total), 0) FROM Orders o WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To
          AND (@BranchId IS NULL OR o.BranchId = @BranchId)) AS OrdersTotal,
       (SELECT ISNULL(SUM(x.Sales), 0) FROM (SELECT SUM(o.Total) AS Sales FROM Orders o WHERE o.Status IN ('Completed', 'Paid')
          AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
          GROUP BY CAST(o.OrderDate AS date)) x) AS GraphTotal,
       (SELECT ISNULL(SUM(x.Sales), 0) FROM (SELECT SUM(o.Total) AS Sales FROM Orders o WHERE o.Status IN ('Completed', 'Paid')
          AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
          GROUP BY DATEPART(HOUR, o.OrderDate)) x) AS HourGraphTotal;
