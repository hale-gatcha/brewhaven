/* =================================================================================================
   011_RetentionActions.sql  —  run on EVERY tenant database. Safe to re-run. No GO lines: paste it as one block.
   Needs the earlier migrations (003 + 007 + 010) or one login with the app (which applies them).
   The app also creates the tables (steps 1-3) automatically on login (DbHelper.SchemaUpgradeSql); step 4 is only here.

   1. CustomerActions       retention actions (the "Actions based on BI" audit log; no edit / delete in the app)
   2. CustomerPromos        promos offered to a customer by a "Send Promo" action
   3. LoyaltyPointsHistory  points history (the app had no history table: earned points live on Orders.PointsEarned and
                            redeemed points in RewardRedemptions); "Give Bonus Points" writes one row here
   4. Sample data           12 sample customers (codes RT-001 .. RT-012) with paid orders + items + payments at the Manager's
                            branch, so 9 of them are at risk (no order for 30+ days), and 10 CustomerActions:
                            4 Returned (a paid order after the action), 3 Pending (< 30 days, no order yet) and
                            3 No Response (30+ days, no order). Skipped when RT-001 already exists.
   ================================================================================================= */

-- 1. CustomerActions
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

-- 2. CustomerPromos
IF OBJECT_ID('dbo.CustomerPromos', 'U') IS NULL
    EXEC('CREATE TABLE dbo.CustomerPromos(
            CustomerPromoId INT IDENTITY CONSTRAINT PK_CustomerPromos PRIMARY KEY,
            CustomerId INT NOT NULL CONSTRAINT FK_CustomerPromos_Customer REFERENCES dbo.Customers(CustomerId),
            PromotionId INT NOT NULL CONSTRAINT FK_CustomerPromos_Promo REFERENCES dbo.Promotions(PromotionId),
            ActionId INT NULL CONSTRAINT FK_CustomerPromos_Action REFERENCES dbo.CustomerActions(ActionId),
            OfferedAt DATETIME2 NOT NULL CONSTRAINT DF_CustomerPromos_OfferedAt DEFAULT GETDATE(),
            OfferedBy INT NOT NULL CONSTRAINT FK_CustomerPromos_User REFERENCES dbo.Users(UserId))');

-- 3. LoyaltyPointsHistory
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

-- 4. Sample data (only once)
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerCode = N'RT-001')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    -- The Manager's branch, that Manager, and a Staff user there (fallbacks keep the script working on any data).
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
    DECLARE @Promo INT = (SELECT TOP 1 PromotionId FROM dbo.Promotions
                          WHERE IsActive = 1 AND CAST(GETDATE() AS date) BETWEEN StartDate AND EndDate
                            AND (BranchId IS NULL OR BranchId = @Branch) ORDER BY PromotionId);
    DECLARE @Today DATETIME2 = CAST(CAST(GETDATE() AS date) AS datetime2);

    -- 12 sample customers
    DECLARE @C TABLE (Code NVARCHAR(20), Name NVARCHAR(100), Contact NVARCHAR(11), Points INT);
    INSERT @C VALUES
        (N'RT-001', N'Carla Mendoza',     N'09171110001', 40),  (N'RT-002', N'Jerome Villanueva', N'09171110002', 75),
        (N'RT-003', N'Bea Santiago',      N'09171110003', 120), (N'RT-004', N'Paolo Ramos',       N'09171110004', 60),
        (N'RT-005', N'Trisha Gonzales',   N'09171110005', 90),  (N'RT-006', N'Miguel Fernandez',  N'09171110006', 35),
        (N'RT-007', N'Andrea Bautista',   N'09171110007', 150), (N'RT-008', N'Kevin Aquino',      N'09171110008', 210),
        (N'RT-009', N'Liza Navarro',      N'09171110009', 45),  (N'RT-010', N'Ramon Castillo',    N'09171110010', 25),
        (N'RT-011', N'Joy Pascual',       N'09171110011', 95),  (N'RT-012', N'Nico Salazar',      N'09171110012', 15);
    INSERT INTO dbo.Customers (FullName, ContactNumber, Email, LoyaltyPoints, IsActive, CustomerCode, Notes, CreatedAt)
    SELECT c.Name, c.Contact, NULL, c.Points, 1, c.Code, N'Sample customer for Retention Actions', DATEADD(DAY, -170, SYSUTCDATETIME())
    FROM @C c;

    -- Paid orders (DaysAgo / hour of day / quantity). Returned customers have an order a few days after their action.
    DECLARE @O TABLE (Id INT IDENTITY, Code NVARCHAR(20), DaysAgo INT, Hr INT, Qty INT);
    INSERT @O (Code, DaysAgo, Hr, Qty) VALUES
        (N'RT-001', 120, 9, 2), (N'RT-001', 95, 15, 1), (N'RT-001', 35, 10, 2),                        -- at risk, no action yet
        (N'RT-002', 150, 8, 1), (N'RT-002', 60, 14, 3),                                                -- at risk, no action yet
        (N'RT-003', 110, 9, 2), (N'RT-003', 75, 16, 2), (N'RT-003', 38, 11, 1),                        -- action 45 days ago, returned 38
        (N'RT-004', 130, 10, 1), (N'RT-004', 70, 13, 2), (N'RT-004', 27, 15, 2),                       -- action 32 days ago, returned 27
        (N'RT-005', 100, 8, 2), (N'RT-005', 55, 17, 1), (N'RT-005', 16, 9, 3),                         -- action 20 days ago, returned 16
        (N'RT-006', 90, 12, 1), (N'RT-006', 48, 10, 2), (N'RT-006', 5, 14, 1),                         -- action 9 days ago, returned 5
        (N'RT-007', 120, 9, 2), (N'RT-007', 42, 15, 1),                                                -- action 12 days ago: pending
        (N'RT-008', 130, 11, 1), (N'RT-008', 100, 9, 2), (N'RT-008', 75, 16, 2), (N'RT-008', 50, 16, 2), -- action 6 days ago: pending
        (N'RT-009', 80, 10, 3), (N'RT-009', 36, 13, 1),                                                -- action 3 days ago: pending
        (N'RT-010', 140, 9, 2), (N'RT-010', 72, 12, 1),                                                -- action 40 days ago: no response
        (N'RT-011', 160, 14, 1), (N'RT-011', 85, 10, 2),                                               -- action 42 days ago: no response
        (N'RT-012', 130, 8, 2), (N'RT-012', 90, 15, 1);                                                -- action 38 days ago: no response

    DECLARE @i INT = 1, @n INT = (SELECT COUNT(*) FROM @O), @cid INT, @when DATETIME2, @qty INT, @total DECIMAL(12,2), @oid INT;
    WHILE @i <= @n
    BEGIN
        SELECT @cid = c.CustomerId, @when = DATEADD(HOUR, o.Hr, DATEADD(DAY, -o.DaysAgo, @Today)), @qty = o.Qty
        FROM @O o INNER JOIN dbo.Customers c ON c.CustomerCode = o.Code WHERE o.Id = @i;
        SET @total = @qty * @Price;   -- Subtotal = Total = sum of the order line = amount paid (no discount)
        INSERT INTO dbo.Orders (BranchId, CustomerId, StaffUserId, OrderType, Status, Subtotal, Discount, Total, PointsEarned, OrderDate)
        VALUES (@Branch, @cid, @Staff, CASE WHEN @i % 3 = 0 THEN N'Takeout' ELSE N'Dine-In' END, N'Paid', @total, 0, @total, FLOOR(@total / 10), @when);
        SET @oid = SCOPE_IDENTITY();
        INSERT INTO dbo.OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, Size) VALUES (@oid, @Item, @qty, @Price, N'Regular');
        INSERT INTO dbo.Payments (OrderId, Method, AmountPaid, ChangeAmount, PaidAt, ReceivedByUserId) VALUES (@oid, N'Cash', @total, 0, @when, @Staff);
        SET @i += 1;
    END

    -- 10 retention actions (DaysAgo of the action; days inactive at that time; reason written from the BI data)
    DECLARE @A TABLE (Id INT IDENTITY, Code NVARCHAR(20), DaysAgo INT, LastOrderDaysAgo INT, ActionType NVARCHAR(30), Points INT NULL, Reason NVARCHAR(1000));
    INSERT @A (Code, DaysAgo, LastOrderDaysAgo, ActionType, Points, Reason) VALUES
        (N'RT-003', 45, 75, N'Send Promo', NULL, N'Ordered about every five weeks until a month ago; 30 days without a visit, so we sent an active promo to bring her back.'),
        (N'RT-004', 32, 70, N'Give Bonus Points', 50, N'Regular buyer whose visits stopped 38 days ago; 50 bonus points puts him close to a free drink reward.'),
        (N'RT-005', 20, 55, N'Personal Follow-up', NULL, N'Used to come in twice a month; called after 35 days with no orders to ask about her last visit and invite her back.'),
        (N'RT-006', 9, 48, N'Birthday/Special Offer', NULL, N'Birthday is this month and no visit for 39 days; offered a free pastry with his next drink.'),
        (N'RT-007', 12, 42, N'Send Promo', NULL, N'High spender who has not ordered for 30 days; sending the current promo to win back her usual weekend visit.'),
        (N'RT-008', 6, 50, N'Give Bonus Points', 100, N'Loyal customer with 4 past orders but 44 days inactive; 100 bonus points to encourage a return before he forgets us.'),
        (N'RT-009', 3, 36, N'Personal Follow-up', NULL, N'Logged a complaint on her last visit 33 days ago and has not returned; called to apologize and follow up.'),
        (N'RT-010', 40, 72, N'Other', NULL, N'Staff learned he moved to a nearby office; 32 days inactive, so we added him to our office delivery flyer list.'),
        (N'RT-011', 42, 85, N'Send Promo', NULL, N'Ordered monthly for half a year, now 43 days without a visit; sent a promo to remind her of her usual order.'),
        (N'RT-012', 38, 90, N'Give Bonus Points', 30, N'Occasional customer, 52 days inactive; a small 30-point bonus to test whether points bring him back.');

    DECLARE @aid INT, @code NVARCHAR(20), @days INT, @last DATETIME2, @type NVARCHAR(30), @pts INT, @reason NVARCHAR(1000), @newId INT, @name NVARCHAR(100);
    SET @i = 1; SET @n = (SELECT COUNT(*) FROM @A);
    WHILE @i <= @n
    BEGIN
        SELECT @code = a.Code, @when = DATEADD(HOUR, 14, DATEADD(DAY, -a.DaysAgo, @Today)), @days = a.LastOrderDaysAgo - a.DaysAgo,
               @last = DATEADD(DAY, -a.LastOrderDaysAgo, @Today),
               @type = CASE WHEN a.ActionType = N'Send Promo' AND @Promo IS NULL THEN N'Personal Follow-up' ELSE a.ActionType END,
               @pts = a.Points, @reason = a.Reason
        FROM @A a WHERE a.Id = @i;
        SELECT @cid = CustomerId, @name = FullName FROM dbo.Customers WHERE CustomerCode = @code;

        INSERT INTO dbo.CustomerActions (CustomerId, BranchId, TriggerType, TriggerDetail, DaysInactive, LastOrderDate, ActionType, PromoId, BonusPoints, Reason, ActionDate, CreatedBy)
        VALUES (@cid, @Branch, N'Inactive',
                N'No order in ' + CAST(@days AS nvarchar(10)) + N' days (last order ' + FORMAT(@last, 'MMM d, yyyy', 'en-US') + N')',
                @days, CAST(@last AS date), @type, CASE WHEN @type = N'Send Promo' THEN @Promo END,
                CASE WHEN @type = N'Give Bonus Points' THEN @pts END, @reason, @when, @Manager);
        SET @newId = SCOPE_IDENTITY();

        IF @type = N'Give Bonus Points'
        BEGIN
            UPDATE dbo.Customers SET LoyaltyPoints = LoyaltyPoints + @pts WHERE CustomerId = @cid;
            INSERT INTO dbo.LoyaltyPointsHistory (CustomerId, PointsChange, BalanceAfter, Source, Description, ActionId, CreatedBy, CreatedAt)
            SELECT @cid, @pts, LoyaltyPoints, N'Retention Action', N'Bonus points (sample)', @newId, @Manager, @when FROM dbo.Customers WHERE CustomerId = @cid;
        END
        IF @type = N'Send Promo'
            INSERT INTO dbo.CustomerPromos (CustomerId, PromotionId, ActionId, OfferedAt, OfferedBy) VALUES (@cid, @Promo, @newId, @when, @Manager);
        IF OBJECT_ID('dbo.ActivityLog', 'U') IS NOT NULL
            INSERT INTO dbo.ActivityLog (ActivityType, Description, UserId, BranchId, CreatedAt)
            VALUES (N'RetentionAction', N'Retention action for ' + @name + N': ' + @type, @Manager, @Branch, @when);
        SET @i += 1;
    END

    COMMIT TRANSACTION;
END
