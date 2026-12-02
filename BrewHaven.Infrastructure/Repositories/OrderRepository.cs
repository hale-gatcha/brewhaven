using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// Orders: menu with stock for Place Order, promos / rewards usable at payment, saving a paid order (order, items, stock,
/// points and payment in ONE transaction) and loading an order for details and receipts.
/// </summary>
public sealed class OrderRepository
{
    // ---- Place Order lookups -----------------------------------------------------------------------------

    /// <summary>Menu items with the branch's stock (Stock is NULL when the item isn't stock-tracked at that branch).</summary>
    public DataTable GetMenuWithStock(int branchId) => Query("""
        SELECT m.MenuItemId, m.ItemName, m.Category, ISNULL(m.Description, '') AS Description, m.Price, m.IsAvailable, inv.Stock
        FROM MenuItems m
        OUTER APPLY (SELECT SUM(i.Quantity) AS Stock FROM Inventory i WHERE i.MenuItemId = m.MenuItemId AND i.BranchId = @BranchId AND i.IsArchived = 0) inv
        ORDER BY m.Category, m.ItemName
        """, P("@BranchId", SqlDbType.Int, branchId));

    /// <summary>Active customers as "Name · Code · Contact" for the order's Customer dropdown.</summary>
    public DataTable GetCustomerOptions() => Query("""
        SELECT CustomerId, FullName + ' · ' + ISNULL(CustomerCode, '') + ' · ' + ISNULL(ContactNumber, '') AS Display
        FROM Customers WHERE IsActive = 1 AND IsArchived = 0 ORDER BY FullName
        """);

    /// <summary>Promos usable on an order: active, in date, this branch (or all), no points needed.</summary>
    public DataTable GetOrderPromos(int branchId) => Query("""
        SELECT PromotionId, PromotionName + ' (' + CASE WHEN DiscountType = 'Fixed' THEN 'PHP ' + CONVERT(nvarchar(20), DiscountValue)
               ELSE CONVERT(nvarchar(20), CAST(DiscountValue AS decimal(5,2))) + '%' END + ' off)' AS Name, DiscountType, DiscountValue
        FROM Promotions
        WHERE IsActive = 1 AND CAST(GETDATE() AS date) BETWEEN StartDate AND EndDate
          AND (BranchId IS NULL OR BranchId = @BranchId) AND ISNULL(PointsRequired, 0) = 0
        ORDER BY PromotionName
        """, P("@BranchId", SqlDbType.Int, branchId));

    /// <summary>Active rewards a customer with <paramref name="points"/> can afford (pass -1 for none).</summary>
    public DataTable GetAffordableRewards(int points) => Query("""
        SELECT RewardId, RewardName + ' (' + CAST(PointsRequired AS nvarchar(10)) + ' pts = PHP ' + CONVERT(nvarchar(20), DiscountValue) + ' off)' AS Name,
               PointsRequired, DiscountValue
        FROM Rewards WHERE IsActive = 1 AND PointsRequired <= @Points ORDER BY PointsRequired
        """, P("@Points", SqlDbType.Int, points));

    // ---- Availability ------------------------------------------------------------------------------------

    /// <summary>
    /// Throws InvalidOperationException (with a message for the user) if any menu item in the cart is unavailable
    /// or doesn't have enough stock at the branch. Runs inside the saving transaction so nothing can change in between.
    /// </summary>
    private static void CheckAvailability(SqlTransaction tx, int branchId, IEnumerable<OrderDraftLine> lines)
    {
        foreach (var item in lines.GroupBy(l => (l.MenuItemId, l.Name)))
        {
            DataTable check = Query(tx, """
                SELECT m.IsAvailable,
                       (SELECT SUM(i.Quantity) FROM Inventory i WITH (UPDLOCK) WHERE i.MenuItemId = m.MenuItemId AND i.BranchId = @BranchId AND i.IsArchived = 0) AS Stock
                FROM MenuItems m WHERE m.MenuItemId = @Id
                """, P("@Id", SqlDbType.Int, item.Key.MenuItemId), P("@BranchId", SqlDbType.Int, branchId));
            if (check.Rows.Count == 0 || !(bool)check.Rows[0]["IsAvailable"])
                throw new InvalidOperationException($"{item.Key.Name} is no longer available. Take it out of the cart.");
            int needed = item.Sum(l => l.Qty);
            if (check.Rows[0]["Stock"] is int stock && stock < needed)
                throw new InvalidOperationException(stock <= 0
                    ? $"{item.Key.Name} is out of stock. Take it out of the cart."
                    : $"Only {stock} {item.Key.Name} left in stock (the cart has {needed}).");
        }
    }

    /// <summary>Same check without saving anything (used before opening the payment pop-up).</summary>
    public void CheckAvailability(int branchId, IEnumerable<OrderDraftLine> lines)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();
        CheckAvailability(tx, branchId, lines);
        tx.Rollback();   // read-only: release the locks
    }

    // ---- Paying an order -----------------------------------------------------------------------------------

    /// <summary>
    /// Saves a paid order in ONE transaction: re-checks availability, promo and reward; saves the order (Paid) and its items;
    /// deducts stock (+ stock movements); records points redeemed / earned; saves the payment.
    /// Returns the new order number and the change given. Throws InvalidOperationException when a business rule fails
    /// (nothing is saved).
    /// </summary>
    public (int OrderId, decimal Change) PlaceAndPay(OrderDraft draft, PaymentRequest payment, int userId)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();

        // 1. Items still available and in stock; the branch and customer not archived since the screen loaded.
        CheckAvailability(tx, draft.BranchId, draft.Lines);
        if (Scalar(tx, "SELECT 1 FROM Branches WHERE BranchId = @Id AND IsArchived = 0", P("@Id", SqlDbType.Int, draft.BranchId)) is null)
            throw new InvalidOperationException("This branch was archived. Pick another branch.");
        if (draft.CustomerId is int customerId
            && Scalar(tx, "SELECT 1 FROM Customers WHERE CustomerId = @Id AND IsArchived = 0", P("@Id", SqlDbType.Int, customerId)) is null)
            throw new InvalidOperationException("This customer was archived. Pick another customer or order as Walk-In.");

        // 2. Promo (re-checked: active, in date, this branch, no points needed).
        decimal subtotal = draft.Subtotal, discount = 0m;
        int? promotionId = null;
        if (payment.PromotionId is int promoId)
        {
            DataTable promo = Query(tx, """
                SELECT DiscountType, DiscountValue FROM Promotions
                WHERE PromotionId = @Id AND IsActive = 1 AND CAST(GETDATE() AS date) BETWEEN StartDate AND EndDate
                  AND (BranchId IS NULL OR BranchId = @BranchId) AND ISNULL(PointsRequired, 0) = 0
                """, P("@Id", SqlDbType.Int, promoId), P("@BranchId", SqlDbType.Int, draft.BranchId));
            if (promo.Rows.Count == 0) throw new InvalidOperationException("The selected promo is no longer active or has expired. Choose another.");
            discount += OrderRules.PromoDiscount((string)promo.Rows[0]["DiscountType"], (decimal)promo.Rows[0]["DiscountValue"], subtotal);
            promotionId = promoId;
        }

        // 3. Reward (re-checked: active; points deducted only if the customer still has enough).
        int? rewardId = null; int rewardPoints = 0;
        if (draft.CustomerId is int cid && payment.RewardId is int rid)
        {
            DataTable reward = Query(tx, "SELECT PointsRequired, DiscountValue FROM Rewards WHERE RewardId = @Id AND IsActive = 1", P("@Id", SqlDbType.Int, rid));
            if (reward.Rows.Count == 0) throw new InvalidOperationException("The selected reward is no longer available.");
            rewardPoints = (int)reward.Rows[0]["PointsRequired"];
            if (Execute(tx, "UPDATE Customers SET LoyaltyPoints = LoyaltyPoints - @Pts WHERE CustomerId = @Id AND LoyaltyPoints >= @Pts",
                    P("@Pts", SqlDbType.Int, rewardPoints), P("@Id", SqlDbType.Int, cid)) == 0)
                throw new InvalidOperationException("The customer doesn't have enough points for that reward.");
            discount += (decimal)reward.Rows[0]["DiscountValue"];
            rewardId = rid;
        }

        discount = Math.Min(discount, subtotal);
        decimal total = subtotal - discount;
        decimal paid = payment.Method == "Cash" ? payment.AmountTendered : total;
        if (paid < total) throw new InvalidOperationException($"Amount tendered must be at least PHP {total:N2}.");
        decimal change = paid - total;
        int earned = draft.CustomerId is null ? 0 : OrderRules.PointsFor(total);

        // 4. The order (Paid) and its items.
        int orderId = Convert.ToInt32(Scalar(tx, """
            INSERT INTO Orders (BranchId, CustomerId, StaffUserId, OrderType, Status, Subtotal, Discount, Total, PointsEarned, TableNumber, PromotionId, OrderDate)
            OUTPUT INSERTED.OrderId
            VALUES (@BranchId, @CustomerId, @UserId, @Type, 'Paid', @Subtotal, @Discount, @Total, @Earned, @Table, @PromoId, SYSDATETIME())
            """,
            P("@BranchId", SqlDbType.Int, draft.BranchId), P("@CustomerId", SqlDbType.Int, draft.CustomerId),
            P("@UserId", SqlDbType.Int, userId), P("@Type", SqlDbType.NVarChar, draft.OrderType, 10),
            P("@Subtotal", SqlDbType.Decimal, subtotal), P("@Discount", SqlDbType.Decimal, discount), P("@Total", SqlDbType.Decimal, total),
            P("@Earned", SqlDbType.Int, earned), P("@Table", SqlDbType.Int, draft.TableNumber), P("@PromoId", SqlDbType.Int, promotionId)));
        foreach (OrderDraftLine line in draft.Lines)
            Execute(tx, "INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, Size) VALUES (@OrderId, @MenuItemId, @Qty, @Price, @Size)",
                P("@OrderId", SqlDbType.Int, orderId), P("@MenuItemId", SqlDbType.Int, line.MenuItemId), P("@Qty", SqlDbType.Int, line.Qty),
                P("@Price", SqlDbType.Decimal, line.UnitPrice), P("@Size", SqlDbType.NVarChar, line.Size, 10));

        // 5. Stock out for the items sold (+ StockMovements rows).
        DeductStock(tx, orderId, draft.BranchId, userId);

        // 6. Points: record the redemption, add the points earned.
        if (draft.CustomerId is int customer)
        {
            if (rewardId is not null)
                Execute(tx, """
                    INSERT INTO RewardRedemptions (CustomerId, RewardId, PointsRedeemed, OrderId, RedemptionCode, ProcessedByUserId)
                    VALUES (@CustomerId, @RewardId, @Pts, @OrderId, @Code, @UserId)
                    """, P("@CustomerId", SqlDbType.Int, customer), P("@RewardId", SqlDbType.Int, rewardId), P("@Pts", SqlDbType.Int, rewardPoints),
                    P("@OrderId", SqlDbType.Int, orderId), P("@Code", SqlDbType.NVarChar, OrderRules.NewCode("RD"), 20), P("@UserId", SqlDbType.Int, userId));
            if (earned > 0)
                Execute(tx, "UPDATE Customers SET LoyaltyPoints = LoyaltyPoints + @Pts WHERE CustomerId = @Id",
                    P("@Pts", SqlDbType.Int, earned), P("@Id", SqlDbType.Int, customer));
        }

        // 7. The payment.
        Execute(tx, """
            INSERT INTO Payments (OrderId, Method, AmountPaid, ChangeAmount, CardType, CardLast4, Provider, ReferenceNumber, ReceivedByUserId, PaidAt)
            VALUES (@OrderId, @Method, @Paid, @Change, @CardType, @Last4, @Provider, @Ref, @UserId, SYSDATETIME())
            """,
            P("@OrderId", SqlDbType.Int, orderId), P("@Method", SqlDbType.NVarChar, payment.Method, 10),
            P("@Paid", SqlDbType.Decimal, paid), P("@Change", SqlDbType.Decimal, change),
            P("@CardType", SqlDbType.NVarChar, payment.Method == "Card" ? payment.CardType : null, 20),
            P("@Last4", SqlDbType.Char, payment.Method == "Card" ? payment.CardLast4 : null, 4),
            P("@Provider", SqlDbType.NVarChar, payment.Method == "E-Wallet" ? payment.Provider : null, 20),
            P("@Ref", SqlDbType.NVarChar, payment.Method switch { "Card" => payment.ApprovalReference, "E-Wallet" => payment.WalletReference, _ => null }, 50),
            P("@UserId", SqlDbType.Int, userId));

        tx.Commit();
        return (orderId, change);
    }

    /// <summary>
    /// Takes the sold quantities of an order out of the branch's inventory (only for menu items that are linked
    /// to an inventory item) and records a Stock Out movement for each. Throws InvalidOperationException
    /// when there isn't enough stock, so the caller rolls back.
    /// </summary>
    private static void DeductStock(SqlTransaction tx, int orderId, int branchId, int userId)
    {
        DataTable sold = Query(tx, """
            SELECT oi.MenuItemId, mi.ItemName, SUM(oi.Quantity) AS Qty
            FROM OrderItems oi INNER JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
            WHERE oi.OrderId = @OrderId GROUP BY oi.MenuItemId, mi.ItemName
            """, P("@OrderId", SqlDbType.Int, orderId));

        foreach (DataRow item in sold.Rows)
        {
            int menuItemId = (int)item["MenuItemId"], needed = (int)item["Qty"];
            DataTable stock = Query(tx, """
                SELECT InventoryId, Quantity FROM Inventory WITH (UPDLOCK, ROWLOCK)
                WHERE BranchId = @BranchId AND MenuItemId = @MenuItemId AND IsArchived = 0 ORDER BY Quantity DESC
                """, P("@BranchId", SqlDbType.Int, branchId), P("@MenuItemId", SqlDbType.Int, menuItemId));
            if (stock.Rows.Count == 0) continue;   // this menu item isn't stock-tracked at this branch

            int available = stock.Rows.Cast<DataRow>().Sum(s => (int)s["Quantity"]);
            if (available < needed)
                throw new InvalidOperationException($"Not enough stock for {item["ItemName"]}: {needed} needed, {available} left.");

            foreach (DataRow s in stock.Rows)
            {
                if (needed == 0) break;
                int take = Math.Min(needed, (int)s["Quantity"]);
                if (take == 0) continue;
                int inventoryId = (int)s["InventoryId"];
                Execute(tx, "UPDATE Inventory SET Quantity = Quantity - @Qty, UpdatedAt = SYSUTCDATETIME() WHERE InventoryId = @Id",
                    P("@Qty", SqlDbType.Int, take), P("@Id", SqlDbType.Int, inventoryId));
                Execute(tx, """
                    INSERT INTO StockMovements (InventoryId, MovementType, Quantity, Reason, MovementDate, UserId, OrderId)
                    VALUES (@Id, 'Out', @Qty, @Reason, CAST(GETDATE() AS date), @UserId, @OrderId)
                    """,
                    P("@Id", SqlDbType.Int, inventoryId), P("@Qty", SqlDbType.Int, take),
                    P("@Reason", SqlDbType.NVarChar, $"Sale - Order #{orderId}", 200),
                    P("@UserId", SqlDbType.Int, userId), P("@OrderId", SqlDbType.Int, orderId));
                needed -= take;
            }
        }
    }

    // ---- Loading an order ----------------------------------------------------------------------------------

    /// <summary>Header, items, payment and any points redeemed for one order (details pop-up and receipt), or null.</summary>
    public OrderInfo? Load(int orderId)
    {
        DataTable h = Query("""
            SELECT o.OrderId, o.OrderDate, o.BranchId, b.BranchName, b.Address, b.ContactNumber,
                   o.CustomerId, c.FullName, c.CustomerCode, ISNULL(c.LoyaltyPoints, 0) AS Points, u.FullName AS Staff,
                   o.OrderType, o.TableNumber, o.Status, o.Subtotal, o.Discount, o.Total, o.PointsEarned,
                   o.PromotionId, p.PromotionName
            FROM Orders o
            INNER JOIN Branches b ON b.BranchId = o.BranchId
            INNER JOIN Users u ON u.UserId = o.StaffUserId
            LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
            LEFT JOIN Promotions p ON p.PromotionId = o.PromotionId
            WHERE o.OrderId = @Id
            """, P("@Id", SqlDbType.Int, orderId));
        if (h.Rows.Count == 0) return null;
        DataRow r = h.Rows[0];
        var info = new OrderInfo
        {
            OrderId = (int)r["OrderId"], OrderDate = (DateTime)r["OrderDate"], BranchId = (int)r["BranchId"], BranchName = (string)r["BranchName"],
            BranchAddress = r["Address"] as string, BranchContact = r["ContactNumber"] as string,
            CustomerId = r["CustomerId"] as int?, CustomerName = r["FullName"] as string ?? "Walk-in guest", CustomerCode = r["CustomerCode"] as string,
            CustomerPoints = (int)r["Points"], StaffName = (string)r["Staff"], OrderType = (string)r["OrderType"], TableNumber = r["TableNumber"] as int?,
            Status = (string)r["Status"], Subtotal = (decimal)r["Subtotal"], Discount = (decimal)r["Discount"], Total = (decimal)r["Total"],
            PointsEarned = (int)r["PointsEarned"], PromotionId = r["PromotionId"] as int?, PromotionName = r["PromotionName"] as string,
        };

        info.Items = Query("""
            SELECT oi.MenuItemId, mi.ItemName AS Item, ISNULL(oi.Size, '-') AS Size, oi.Quantity AS Qty,
                   oi.UnitPrice AS [Unit Price], oi.LineTotal AS [Line Total]
            FROM OrderItems oi INNER JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
            WHERE oi.OrderId = @Id ORDER BY oi.OrderItemId
            """, P("@Id", SqlDbType.Int, orderId));

        DataTable pay = Query("""
            SELECT TOP 1 p.Method, p.AmountPaid, p.ChangeAmount, p.CardType, p.CardLast4, p.Provider, p.ReferenceNumber, p.PaidAt, u.FullName AS ReceivedBy
            FROM Payments p LEFT JOIN Users u ON u.UserId = p.ReceivedByUserId
            WHERE p.OrderId = @Id ORDER BY p.PaidAt DESC
            """, P("@Id", SqlDbType.Int, orderId));
        if (pay.Rows.Count > 0)
        {
            DataRow p = pay.Rows[0];
            info.Payment = new PaymentInfo
            {
                Method = (string)p["Method"], AmountPaid = (decimal)p["AmountPaid"], ChangeAmount = (decimal)p["ChangeAmount"],
                CardType = p["CardType"] as string, CardLast4 = p["CardLast4"] as string, Provider = p["Provider"] as string,
                ReferenceNumber = p["ReferenceNumber"] as string, PaidAt = (DateTime)p["PaidAt"], ReceivedBy = p["ReceivedBy"] as string,
            };
        }

        info.RedemptionNote = Scalar("""
            SELECT TOP 1 COALESCE(r.RewardName, pr.PromotionName) + ' (-' + CAST(rr.PointsRedeemed AS nvarchar(10)) + ' pts)'
            FROM RewardRedemptions rr LEFT JOIN Rewards r ON r.RewardId = rr.RewardId LEFT JOIN Promotions pr ON pr.PromotionId = rr.PromotionId
            WHERE rr.OrderId = @Id
            """, P("@Id", SqlDbType.Int, orderId)) as string;
        return info;
    }
}
