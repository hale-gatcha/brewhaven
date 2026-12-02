/* =================================================================================================
   013_LowSatisfactionSample.sql  —  run on EVERY tenant database. Safe to re-run. No GO lines: paste it as one block.
   Needs 007 (Customer Concerns) and 011 (Retention Actions) first.

   Sample data for the "Low Satisfaction" retention trigger (Retention Actions > At-Risk Customers > Trigger).
   No schema change: CustomerActions.TriggerType is NVARCHAR(30) with no CHECK, so 'Low Satisfaction' already fits.

   The trigger (CustomerActionsRepository.GetLowSatisfactionCustomers): a registered customer with at least one paid order
   who, at the Manager's branch in the last N days (default 60), filed a Complaint or gave a Feedback rating of 1-2 stars
   (the "Negative" band of the Customer Sentiment graph).

   Adds 5 customers (codes RS-001 .. RS-005) who still order regularly, so the Inactive trigger does NOT flag them,
   but who have recent complaints / low ratings, so the Low Satisfaction trigger does. Skipped when RS-001 already exists.
   ================================================================================================= */

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerCode = N'RS-001')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    -- The Manager's branch and a Staff user there (same fallbacks as 011).
    DECLARE @Branch INT = COALESCE(
        (SELECT TOP 1 u.BranchId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
         WHERE r.RoleName = N'Manager' AND u.BranchId IS NOT NULL AND u.IsActive = 1 ORDER BY u.UserId),
        (SELECT MIN(BranchId) FROM dbo.Branches));
    DECLARE @Manager INT = COALESCE(
        (SELECT TOP 1 u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
         WHERE r.RoleName = N'Manager' AND u.BranchId = @Branch ORDER BY u.UserId),
        (SELECT MIN(UserId) FROM dbo.Users));
    DECLARE @Staff INT = COALESCE(
        (SELECT TOP 1 u.UserId FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId
         WHERE r.RoleName = N'Staff' AND u.BranchId = @Branch ORDER BY u.UserId), @Manager);
    DECLARE @Item INT, @Price DECIMAL(12,2);
    SELECT TOP 1 @Item = MenuItemId, @Price = Price FROM dbo.MenuItems WHERE IsAvailable = 1 AND Price > 0 ORDER BY MenuItemId;
    DECLARE @Today DATETIME2 = CAST(CAST(GETDATE() AS date) AS datetime2);

    -- 5 sample customers
    DECLARE @C TABLE (Code NVARCHAR(20), Name NVARCHAR(100), Contact NVARCHAR(11), Points INT);
    INSERT @C VALUES
        (N'RS-001', N'Hannah Lim',       N'09172220001', 80),
        (N'RS-002', N'Daniel Reyes',     N'09172220002', 55),
        (N'RS-003', N'Grace Tan',        N'09172220003', 130),
        (N'RS-004', N'Oscar Dela Cruz',  N'09172220004', 40),
        (N'RS-005', N'Ivy Morales',      N'09172220005', 65);
    INSERT INTO dbo.Customers (FullName, ContactNumber, Email, LoyaltyPoints, IsActive, CustomerCode, Notes, CreatedAt)
    SELECT c.Name, c.Contact, NULL, c.Points, 1, c.Code, N'Sample customer for the Low Satisfaction trigger', DATEADD(DAY, -120, SYSUTCDATETIME())
    FROM @C c;

    -- Recent paid orders (all within 30 days for most, so they are NOT inactive).
    DECLARE @O TABLE (Id INT IDENTITY, Code NVARCHAR(20), DaysAgo INT, Hr INT, Qty INT);
    INSERT @O (Code, DaysAgo, Hr, Qty) VALUES
        (N'RS-001', 40, 9, 2), (N'RS-001', 20, 14, 1), (N'RS-001', 6, 10, 2),
        (N'RS-002', 50, 8, 1), (N'RS-002', 25, 15, 2), (N'RS-002', 10, 11, 1),
        (N'RS-003', 60, 10, 2), (N'RS-003', 30, 13, 3), (N'RS-003', 12, 16, 2),
        (N'RS-004', 45, 9, 1), (N'RS-004', 15, 12, 2),
        (N'RS-005', 70, 14, 1), (N'RS-005', 35, 10, 2);

    DECLARE @i INT = 1, @n INT = (SELECT COUNT(*) FROM @O), @cid INT, @when DATETIME2, @qty INT, @total DECIMAL(12,2), @oid INT;
    WHILE @i <= @n
    BEGIN
        SELECT @cid = c.CustomerId, @when = DATEADD(HOUR, o.Hr, DATEADD(DAY, -o.DaysAgo, @Today)), @qty = o.Qty
        FROM @O o INNER JOIN dbo.Customers c ON c.CustomerCode = o.Code WHERE o.Id = @i;
        SET @total = @qty * @Price;
        INSERT INTO dbo.Orders (BranchId, CustomerId, StaffUserId, OrderType, Status, Subtotal, Discount, Total, PointsEarned, OrderDate)
        VALUES (@Branch, @cid, @Staff, CASE WHEN @i % 2 = 0 THEN N'Takeout' ELSE N'Dine-In' END, N'Paid', @total, 0, @total, FLOOR(@total / 10), @when);
        SET @oid = SCOPE_IDENTITY();
        INSERT INTO dbo.OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, Size) VALUES (@oid, @Item, @qty, @Price, N'Regular');
        INSERT INTO dbo.Payments (OrderId, Method, AmountPaid, ChangeAmount, PaidAt, ReceivedByUserId) VALUES (@oid, N'Cash', @total, 0, @when, @Staff);
        SET @i += 1;
    END

    -- Complaints and low ratings at the Manager's branch (Rating only on Feedback rows, per CK_Feedback_RatingOnlyFeedback).
    INSERT INTO dbo.Feedback (CustomerId, BranchId, SubmittedByUserId, Type, Category, Subject, Message, Rating, DateSubmitted, Status, SubmittedVia)
    SELECT c.CustomerId, @Branch, @Staff, v.Type, v.Category, v.Subject, v.Message, v.Rating,
           DATEADD(HOUR, v.Hr, DATEADD(DAY, -v.DaysAgo, @Today)), v.Status, N'Walk-in'
    FROM (VALUES
        (N'RS-001', 18, 10, N'Feedback',  N'Product Quality', N'Latte tasted burnt',            N'Ordered my usual latte and it tasted burnt.',            2,    N'Open'),
        (N'RS-001', 5,  9,  N'Complaint', N'Wait Time',       N'Waited 20 minutes for 2 drinks', N'Morning rush, only one barista on the bar.',             NULL, N'Open'),
        (N'RS-002', 9,  15, N'Complaint', N'Staff Behavior',  N'Cashier was rude',               N'Was talked down to when asking about the promo.',        NULL, N'In Progress'),
        (N'RS-003', 11, 16, N'Feedback',  N'Product Quality', N'Cake was dry',                   N'The chocolate cake slice was dry and hard.',             1,    N'Open'),
        (N'RS-004', 14, 12, N'Complaint', N'Price',           N'Charged twice for add-on',        N'Extra shot was charged twice on the receipt.',           NULL, N'In Progress'),
        (N'RS-004', 3,  13, N'Complaint', N'Wait Time',       N'Takeout order not ready',         N'Order placed ahead but was not ready on arrival.',       NULL, N'Open'),
        (N'RS-005', 33, 10, N'Feedback',  N'Cleanliness',     N'Tables were sticky',              N'Several tables were not wiped during the afternoon.',    2,    N'Open')
    ) AS v(Code, DaysAgo, Hr, Type, Category, Subject, Message, Rating, Status)
    INNER JOIN dbo.Customers c ON c.CustomerCode = v.Code;

    COMMIT TRANSACTION;
END
