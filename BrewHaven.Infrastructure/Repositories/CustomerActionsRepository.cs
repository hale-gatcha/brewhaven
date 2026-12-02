using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// Retention Actions (Manager only, own branch): the at-risk customer list (the BI trigger), saving an action in one
/// transaction (action + bonus points + points history + promo offer + ActivityLog) and the action history with its
/// computed Outcome. Every method checks the role, so Admin / Staff / Super Admin can't call them.
/// </summary>
public sealed class CustomerActionsRepository
{
    private const string PaidStatuses = "('Completed', 'Paid')";

    /// <summary>
    /// Shared at-risk rule: the customer has at least one paid order at this branch, and their latest paid order anywhere
    /// is <c>@Days</c> or more days old (a customer who still visits another branch isn't at risk).
    /// Used by the list below and by the Manager dashboard card.
    /// </summary>
    internal const string AtRiskCte = $"""
        WITH Stats AS (
            SELECT o.CustomerId, MAX(o.OrderDate) AS LastOrderDate, COUNT(*) AS TotalOrders, SUM(o.Total) AS TotalSpent,
                   MAX(CASE WHEN o.BranchId = @BranchId THEN 1 ELSE 0 END) AS OrderedHere
            FROM Orders o
            WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses}
            GROUP BY o.CustomerId
        ), AtRisk AS (
            SELECT s.*, DATEDIFF(DAY, CAST(s.LastOrderDate AS date), @Today) AS DaysInactive
            FROM Stats s INNER JOIN Customers c ON c.CustomerId = s.CustomerId
            WHERE s.OrderedHere = 1 AND c.IsActive = 1 AND c.IsArchived = 0 AND DATEDIFF(DAY, CAST(s.LastOrderDate AS date), @Today) >= @Days
        )
        """;

    private static (UserAccount User, int BranchId) Manager()
    {
        UserAccount user = RoleGuard.Require(RoleGuard.Manager);
        return (user, RoleGuard.OwnBranch(user));
    }

    private static SqlParameter[] AtRiskParams(int branchId, int days) =>
        [P("@BranchId", SqlDbType.Int, branchId), P("@Days", SqlDbType.Int, Math.Max(1, days)), P("@Today", SqlDbType.Date, DateTime.Today)];

    // ---- Tab 1: At-Risk Customers ------------------------------------------------------------------

    public List<AtRiskCustomer> GetAtRiskCustomers(int days)
    {
        var (_, branchId) = Manager();
        DataTable t = Query(AtRiskCte + """
            SELECT c.CustomerId, ISNULL(c.CustomerCode, '') AS CustomerCode, c.FullName, c.ContactNumber, c.Email,
                   r.LastOrderDate, r.DaysInactive, r.TotalOrders, r.TotalSpent, c.LoyaltyPoints,
                   la.ActionDate AS LastActionDate, la.ActionType AS LastActionType
            FROM AtRisk r
            INNER JOIN Customers c ON c.CustomerId = r.CustomerId
            OUTER APPLY (SELECT TOP 1 a.ActionDate, a.ActionType FROM CustomerActions a
                         WHERE a.CustomerId = c.CustomerId ORDER BY a.ActionDate DESC, a.ActionId DESC) la
            ORDER BY r.DaysInactive DESC, c.FullName
            """, AtRiskParams(branchId, days));
        return t.Rows.Cast<DataRow>().Select(r => new AtRiskCustomer(
            (int)r["CustomerId"], (string)r["CustomerCode"], (string)r["FullName"], r["ContactNumber"] as string, r["Email"] as string,
            (DateTime)r["LastOrderDate"], (int)r["DaysInactive"], (int)r["TotalOrders"], (decimal)r["TotalSpent"], (int)r["LoyaltyPoints"],
            r["LastActionDate"] as DateTime?, r["LastActionType"] as string,
            RetentionRules.TriggerInactive, RetentionRules.TriggerText((int)r["DaysInactive"], (DateTime)r["LastOrderDate"]))).ToList();
    }

    /// <summary>
    /// Shared Low Satisfaction rule (the action side of the Customer Sentiment and Complaints graphs): a registered customer
    /// with at least one paid order who, at this branch and within the last <c>@Days</c> days, filed a Complaint or gave a
    /// Feedback rating of 1-2 stars (the graph's "Negative" band). Archived concerns are ignored.
    /// </summary>
    private const string LowSatisfactionCte = $"""
        WITH Stats AS (
            SELECT o.CustomerId, MAX(o.OrderDate) AS LastOrderDate, COUNT(*) AS TotalOrders, SUM(o.Total) AS TotalSpent
            FROM Orders o
            WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses}
            GROUP BY o.CustomerId
        ), Unhappy AS (
            SELECT f.CustomerId,
                   SUM(CASE WHEN f.Type = N'Complaint' THEN 1 ELSE 0 END) AS Complaints,
                   SUM(CASE WHEN f.Type = N'Feedback' THEN 1 ELSE 0 END) AS LowRatings,
                   MAX(f.DateSubmitted) AS LatestConcern
            FROM Feedback f
            WHERE f.CustomerId IS NOT NULL AND f.BranchId = @BranchId AND f.IsArchived = 0 AND f.DateSubmitted >= @Since
              AND (f.Type = N'Complaint' OR (f.Type = N'Feedback' AND f.Rating <= @LowRating))
            GROUP BY f.CustomerId
        ), Flagged AS (
            SELECT u.*, s.LastOrderDate, s.TotalOrders, s.TotalSpent, DATEDIFF(DAY, CAST(s.LastOrderDate AS date), @Today) AS DaysInactive
            FROM Unhappy u
            INNER JOIN Stats s ON s.CustomerId = u.CustomerId
            INNER JOIN Customers c ON c.CustomerId = u.CustomerId
            WHERE c.IsActive = 1 AND c.IsArchived = 0
        )
        """;

    private static SqlParameter[] LowSatisfactionParams(int branchId, int days) =>
        [P("@BranchId", SqlDbType.Int, branchId), P("@Since", SqlDbType.DateTime2, DateTime.Today.AddDays(-Math.Max(1, days))),
         P("@LowRating", SqlDbType.Int, RetentionRules.LowRatingMax), P("@Today", SqlDbType.Date, DateTime.Today)];

    /// <summary>Customers flagged by the Low Satisfaction rule, most complaints / low ratings first.</summary>
    public List<AtRiskCustomer> GetLowSatisfactionCustomers(int days)
    {
        var (_, branchId) = Manager();
        days = Math.Max(1, days);
        DataTable t = Query(LowSatisfactionCte + """
            SELECT c.CustomerId, ISNULL(c.CustomerCode, '') AS CustomerCode, c.FullName, c.ContactNumber, c.Email,
                   x.LastOrderDate, x.DaysInactive, x.TotalOrders, x.TotalSpent, c.LoyaltyPoints,
                   x.Complaints, x.LowRatings, x.LatestConcern, lc.Category AS LatestCategory,
                   la.ActionDate AS LastActionDate, la.ActionType AS LastActionType
            FROM Flagged x
            INNER JOIN Customers c ON c.CustomerId = x.CustomerId
            OUTER APPLY (SELECT TOP 1 f.Category FROM Feedback f
                         WHERE f.CustomerId = x.CustomerId AND f.BranchId = @BranchId AND f.IsArchived = 0 AND f.DateSubmitted = x.LatestConcern) lc
            OUTER APPLY (SELECT TOP 1 a.ActionDate, a.ActionType FROM CustomerActions a
                         WHERE a.CustomerId = c.CustomerId ORDER BY a.ActionDate DESC, a.ActionId DESC) la
            ORDER BY x.Complaints + x.LowRatings DESC, x.LatestConcern DESC, c.FullName
            """, LowSatisfactionParams(branchId, days));
        return t.Rows.Cast<DataRow>().Select(r => new AtRiskCustomer(
            (int)r["CustomerId"], (string)r["CustomerCode"], (string)r["FullName"], r["ContactNumber"] as string, r["Email"] as string,
            (DateTime)r["LastOrderDate"], Math.Max(0, (int)r["DaysInactive"]), (int)r["TotalOrders"], (decimal)r["TotalSpent"], (int)r["LoyaltyPoints"],
            r["LastActionDate"] as DateTime?, r["LastActionType"] as string,
            RetentionRules.TriggerLowSatisfaction,
            RetentionRules.SatisfactionTriggerText((int)r["Complaints"], (int)r["LowRatings"], days, (DateTime)r["LatestConcern"], r["LatestCategory"] as string)))
            .ToList();
    }

    /// <summary>Manager dashboard card: how many customers the at-risk rule flags.</summary>
    public int CountAtRisk(int days)
    {
        var (_, branchId) = Manager();
        return Convert.ToInt32(Scalar(AtRiskCte + "SELECT COUNT(*) FROM AtRisk", AtRiskParams(branchId, days)));
    }

    /// <summary>Active, current promos for this branch (or all branches), for "Send Promo".</summary>
    public List<PromoOption> GetActivePromos()
    {
        var (_, branchId) = Manager();
        DataTable t = Query("""
            SELECT PromotionId, PromotionName, DiscountType, ISNULL(DiscountValue, DiscountPercent) AS Value, EndDate
            FROM Promotions
            WHERE IsActive = 1 AND @Today BETWEEN StartDate AND EndDate AND (BranchId IS NULL OR BranchId = @BranchId)
            ORDER BY PromotionName
            """, P("@Today", SqlDbType.Date, DateTime.Today), P("@BranchId", SqlDbType.Int, branchId));
        return t.Rows.Cast<DataRow>().Select(r =>
        {
            decimal value = Convert.ToDecimal(r["Value"]);
            string off = (r["DiscountType"] as string) == "Fixed" ? $"PHP {value:N0} off" : $"{value:0.##}% off";
            return new PromoOption((int)r["PromotionId"], (string)r["PromotionName"], $"{off}, until {(DateTime)r["EndDate"]:MMM d}");
        }).ToList();
    }

    /// <summary>The date of an action taken for this customer within the last <paramref name="days"/> days, or null.</summary>
    public DateTime? GetRecentActionDate(int customerId, int days = RetentionRules.DuplicateWindowDays)
    {
        Manager();
        return Scalar("SELECT MAX(ActionDate) FROM CustomerActions WHERE CustomerId = @Id AND ActionDate >= @Since",
            P("@Id", SqlDbType.Int, customerId), P("@Since", SqlDbType.DateTime2, DateTime.Now.AddDays(-days))) as DateTime?;
    }

    /// <summary>
    /// Saves an action in ONE transaction: the CustomerActions row; for Give Bonus Points the points and a
    /// LoyaltyPointsHistory row; for Send Promo a CustomerPromos row (promo offered to the customer); and an ActivityLog row.
    /// Any error rolls everything back. Returns the new ActionId.
    /// </summary>
    public int Save(NewCustomerAction action)
    {
        var (user, branchId) = Manager();
        if (RetentionRules.Validate(action) is string problem) throw new InvalidOperationException(problem);
        string reason = action.Reason.Trim();

        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();
        try
        {
            // The customer must still exist, be active and not be archived.
            if (Scalar(tx, "SELECT 1 FROM Customers WHERE CustomerId = @Id AND IsActive = 1 AND IsArchived = 0", P("@Id", SqlDbType.Int, action.CustomerId)) is null)
                throw new InvalidOperationException("This customer no longer exists, is inactive or was archived.");

            int? promoId = action.ActionType == RetentionRules.SendPromo ? action.PromoId : null;
            int? points = action.ActionType == RetentionRules.GiveBonusPoints ? action.BonusPoints : null;
            if (promoId is int pid && Scalar(tx, """
                    SELECT 1 FROM Promotions WHERE PromotionId = @Id AND IsActive = 1 AND @Today BETWEEN StartDate AND EndDate
                      AND (BranchId IS NULL OR BranchId = @BranchId)
                    """, P("@Id", SqlDbType.Int, pid), P("@Today", SqlDbType.Date, DateTime.Today), P("@BranchId", SqlDbType.Int, branchId)) is null)
                throw new InvalidOperationException("That promo is no longer active for your branch. Pick another one.");

            DateTime now = DateTime.Now;
            int actionId = Convert.ToInt32(Scalar(tx, """
                INSERT INTO CustomerActions (CustomerId, BranchId, TriggerType, TriggerDetail, DaysInactive, LastOrderDate,
                                             ActionType, PromoId, BonusPoints, Reason, ActionDate, CreatedBy)
                OUTPUT INSERTED.ActionId
                VALUES (@CustomerId, @BranchId, @TriggerType, @TriggerDetail, @Days, @LastOrder, @Type, @PromoId, @Points, @Reason, @Now, @UserId)
                """,
                P("@CustomerId", SqlDbType.Int, action.CustomerId), P("@BranchId", SqlDbType.Int, branchId),
                P("@TriggerType", SqlDbType.NVarChar, action.TriggerType, 30), P("@TriggerDetail", SqlDbType.NVarChar, action.TriggerDetail, 200),
                P("@Days", SqlDbType.Int, action.DaysInactive), P("@LastOrder", SqlDbType.Date, action.LastOrderDate?.Date),
                P("@Type", SqlDbType.NVarChar, action.ActionType, 30), P("@PromoId", SqlDbType.Int, promoId), P("@Points", SqlDbType.Int, points),
                P("@Reason", SqlDbType.NVarChar, reason, 1000), P("@Now", SqlDbType.DateTime2, now), P("@UserId", SqlDbType.Int, user.UserId)));

            if (points is int bonus)
            {
                Execute(tx, "UPDATE Customers SET LoyaltyPoints = LoyaltyPoints + @Pts WHERE CustomerId = @Id",
                    P("@Pts", SqlDbType.Int, bonus), P("@Id", SqlDbType.Int, action.CustomerId));
                Execute(tx, """
                    INSERT INTO LoyaltyPointsHistory (CustomerId, PointsChange, BalanceAfter, Source, Description, ActionId, CreatedBy, CreatedAt)
                    SELECT CustomerId, @Pts, LoyaltyPoints, N'Retention Action', @Description, @ActionId, @UserId, @Now
                    FROM Customers WHERE CustomerId = @Id
                    """,
                    P("@Pts", SqlDbType.Int, bonus), P("@Description", SqlDbType.NVarChar, $"Bonus points: {action.TriggerDetail}", 300),
                    P("@ActionId", SqlDbType.Int, actionId), P("@UserId", SqlDbType.Int, user.UserId), P("@Now", SqlDbType.DateTime2, now),
                    P("@Id", SqlDbType.Int, action.CustomerId));
            }
            if (promoId is int offered)
            {
                Execute(tx, """
                    INSERT INTO CustomerPromos (CustomerId, PromotionId, ActionId, OfferedAt, OfferedBy)
                    VALUES (@CustomerId, @PromoId, @ActionId, @Now, @UserId)
                    """,
                    P("@CustomerId", SqlDbType.Int, action.CustomerId), P("@PromoId", SqlDbType.Int, offered), P("@ActionId", SqlDbType.Int, actionId),
                    P("@Now", SqlDbType.DateTime2, now), P("@UserId", SqlDbType.Int, user.UserId));
            }

            string detail = points is int p2 ? $" ({p2} bonus points)" : promoId is not null ? " (promo offered)" : "";
            Execute(tx, """
                INSERT INTO ActivityLog (ActivityType, Description, UserId, BranchId, CreatedAt)
                VALUES (N'RetentionAction', @Description, @UserId, @BranchId, @Now)
                """,
                P("@Description", SqlDbType.NVarChar, $"Retention action for {action.CustomerName}: {action.ActionType}{detail}", 300),
                P("@UserId", SqlDbType.Int, user.UserId), P("@BranchId", SqlDbType.Int, branchId), P("@Now", SqlDbType.DateTime2, now));

            tx.Commit();
            return actionId;
        }
        catch
        {
            try { tx.Rollback(); } catch (InvalidOperationException) { /* already rolled back by SQL Server */ }
            throw;
        }
    }

    // ---- Tab 2: Action History ---------------------------------------------------------------------

    /// <summary>The Outcome rule in SQL (same as <see cref="RetentionRules.Outcome"/>).</summary>
    private static readonly string OutcomeSql = $"""
        CASE WHEN fo.FirstOrderAfter IS NOT NULL THEN N'Returned'
             WHEN DATEDIFF(DAY, a.ActionDate, @Now) < {RetentionRules.ResponseWindowDays} THEN N'Pending'
             ELSE N'No Response' END
        """;

    private const string FirstOrderAfterApply = $"""
        OUTER APPLY (SELECT MIN(o.OrderDate) AS FirstOrderAfter FROM Orders o
                     WHERE o.CustomerId = a.CustomerId AND o.Status IN {PaidStatuses} AND o.OrderDate > a.ActionDate) fo
        """;

    /// <summary>Action history for the Manager's branch, filtered by date (inclusive days) and type; Outcome computed.</summary>
    public DataTable GetHistory(DateTime from, DateTime to, string? actionType)
    {
        var (_, branchId) = Manager();
        return Query($"""
            SELECT a.ActionId, a.ActionDate AS [Date], c.FullName AS Customer, a.TriggerType + N': ' + a.TriggerDetail AS [Trigger], a.ActionType AS [Action Type],
                   CASE WHEN a.PromoId IS NOT NULL THEN p.PromotionName
                        WHEN a.BonusPoints IS NOT NULL THEN CAST(a.BonusPoints AS nvarchar(10)) + N' points' ELSE N'-' END AS [Promo / Points],
                   CASE WHEN LEN(a.Reason) > 70 THEN LEFT(a.Reason, 67) + N'...' ELSE a.Reason END AS Reason,
                   u.FullName AS [Created By], {OutcomeSql} AS Outcome, fo.FirstOrderAfter AS [Returned On]
            FROM CustomerActions a
            INNER JOIN Customers c ON c.CustomerId = a.CustomerId
            INNER JOIN Users u ON u.UserId = a.CreatedBy
            LEFT JOIN Promotions p ON p.PromotionId = a.PromoId
            {FirstOrderAfterApply}
            WHERE a.BranchId = @BranchId AND a.ActionDate >= @From AND a.ActionDate < @To
              AND (@Type IS NULL OR a.ActionType = @Type)
            ORDER BY a.ActionDate DESC, a.ActionId DESC
            """,
            P("@BranchId", SqlDbType.Int, branchId), P("@From", SqlDbType.DateTime2, from.Date), P("@To", SqlDbType.DateTime2, to.Date.AddDays(1)),
            P("@Type", SqlDbType.NVarChar, actionType, 30), P("@Now", SqlDbType.DateTime2, DateTime.Now));
    }

    /// <summary>All fields of one action (own branch only), or null.</summary>
    public CustomerActionDetails? GetDetails(int actionId)
    {
        var (_, branchId) = Manager();
        DataTable t = Query($"""
            SELECT a.ActionId, a.ActionDate, c.FullName, c.CustomerCode, c.ContactNumber, b.BranchName, a.TriggerType, a.TriggerDetail,
                   a.DaysInactive, a.LastOrderDate, a.ActionType, p.PromotionName, a.BonusPoints, a.Reason, u.FullName AS CreatedBy,
                   {OutcomeSql} AS Outcome, fo.FirstOrderAfter
            FROM CustomerActions a
            INNER JOIN Customers c ON c.CustomerId = a.CustomerId
            INNER JOIN Branches b ON b.BranchId = a.BranchId
            INNER JOIN Users u ON u.UserId = a.CreatedBy
            LEFT JOIN Promotions p ON p.PromotionId = a.PromoId
            {FirstOrderAfterApply}
            WHERE a.ActionId = @Id AND a.BranchId = @BranchId
            """, P("@Id", SqlDbType.Int, actionId), P("@BranchId", SqlDbType.Int, branchId), P("@Now", SqlDbType.DateTime2, DateTime.Now));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new CustomerActionDetails((int)r["ActionId"], (DateTime)r["ActionDate"], (string)r["FullName"], r["CustomerCode"] as string,
            r["ContactNumber"] as string, (string)r["BranchName"], (string)r["TriggerType"], (string)r["TriggerDetail"], (int)r["DaysInactive"],
            r["LastOrderDate"] as DateTime?, (string)r["ActionType"], r["PromotionName"] as string, r["BonusPoints"] as int?, (string)r["Reason"],
            (string)r["CreatedBy"], (string)r["Outcome"], r["FirstOrderAfter"] as DateTime?);
    }
}
