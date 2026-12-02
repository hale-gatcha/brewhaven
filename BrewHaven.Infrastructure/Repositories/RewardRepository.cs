using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Loyalty rewards, points promos and redemptions.</summary>
public sealed class RewardRepository
{
    /// <summary>Active customers with their point balance (Redeem Rewards picker).</summary>
    public DataTable GetCustomersWithPoints() =>
        Query("SELECT CustomerId, FullName, ISNULL(ContactNumber, '') AS ContactNumber, ISNULL(Email, '') AS Email, LoyaltyPoints FROM Customers WHERE IsActive = 1 AND IsArchived = 0 ORDER BY FullName");

    /// <summary>Active rewards plus active, in-date promos that cost points (Kind = Reward / Promo, cheapest first).</summary>
    public DataTable GetAvailable() => Query("""
        SELECT 'Reward' AS Kind, RewardId AS ItemId, RewardName AS Name, PointsRequired AS [Points Required],
               'PHP ' + CONVERT(nvarchar(20), DiscountValue) + ' off' AS Benefit, CAST(NULL AS date) AS [Valid Until]
        FROM Rewards WHERE IsActive = 1
        UNION ALL
        SELECT 'Promo', PromotionId, PromotionName, PointsRequired,
               CASE WHEN DiscountType = 'Fixed' THEN 'PHP ' + CONVERT(nvarchar(20), DiscountValue) + ' off'
                    ELSE CONVERT(nvarchar(20), CAST(DiscountValue AS decimal(5,2))) + '% off' END,
               EndDate
        FROM Promotions
        WHERE IsActive = 1 AND ISNULL(PointsRequired, 0) > 0 AND CAST(GETDATE() AS date) BETWEEN StartDate AND EndDate
        ORDER BY [Points Required]
        """);

    /// <summary>Redemptions between two dates (inclusive), newest first.</summary>
    public DataTable GetHistory(DateTime from, DateTime to) => Query("""
        SELECT rr.RedeemedAt AS [Date], ISNULL(rr.RedemptionCode, '-') AS Code, c.FullName AS Customer,
               COALESCE(r.RewardName, p.PromotionName, '-') AS Item, rr.PointsRedeemed AS Points,
               ISNULL(CAST(rr.OrderId AS nvarchar(10)), '-') AS [Order], ISNULL(u.FullName, '-') AS [Processed By]
        FROM RewardRedemptions rr
        INNER JOIN Customers c ON c.CustomerId = rr.CustomerId
        LEFT JOIN Rewards r ON r.RewardId = rr.RewardId
        LEFT JOIN Promotions p ON p.PromotionId = rr.PromotionId
        LEFT JOIN Users u ON u.UserId = rr.ProcessedByUserId
        WHERE rr.RedeemedAt >= @From AND rr.RedeemedAt < @To
        ORDER BY rr.RedeemedAt DESC
        """, P("@From", SqlDbType.DateTime2, from.Date), P("@To", SqlDbType.DateTime2, to.Date.AddDays(1)));

    /// <summary>
    /// Redeems a reward ("Reward") or points promo ("Promo") for a customer in one transaction: re-checks the item, deducts the points
    /// only if the customer still has enough, and saves a redemption with a new code.
    /// Returns the redemption code and remaining balance; throws <see cref="InvalidOperationException"/> with the reason when it can't.
    /// </summary>
    public (string Code, int RemainingPoints) Redeem(int customerId, string kind, int itemId, int points, int? processedByUserId)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();

        // Re-check the reward / promo inside the transaction (it may have changed since the list was loaded).
        if (kind == "Promo")
        {
            DataTable promo = Query(tx, "SELECT IsActive, StartDate, EndDate, ISNULL(PointsRequired, 0) AS Points FROM Promotions WHERE PromotionId = @Id",
                P("@Id", SqlDbType.Int, itemId));
            if (promo.Rows.Count == 0) throw new InvalidOperationException("This promo no longer exists.");
            DataRow p = promo.Rows[0];
            if (!(bool)p["IsActive"]) throw new InvalidOperationException("This promo is inactive.");
            if (DateTime.Today < (DateTime)p["StartDate"]) throw new InvalidOperationException($"This promo starts on {(DateTime)p["StartDate"]:MMM d, yyyy}.");
            if (DateTime.Today > (DateTime)p["EndDate"]) throw new InvalidOperationException($"This promo expired on {(DateTime)p["EndDate"]:MMM d, yyyy}.");
            if ((int)p["Points"] != points) throw new InvalidOperationException("The points required for this promo changed. Reload the list and try again.");
        }
        else
        {
            DataTable reward = Query(tx, "SELECT IsActive, PointsRequired FROM Rewards WHERE RewardId = @Id", P("@Id", SqlDbType.Int, itemId));
            if (reward.Rows.Count == 0) throw new InvalidOperationException("This reward no longer exists.");
            if (!(bool)reward.Rows[0]["IsActive"]) throw new InvalidOperationException("This reward is inactive.");
            if ((int)reward.Rows[0]["PointsRequired"] != points) throw new InvalidOperationException("The points required for this reward changed. Reload the list and try again.");
        }

        if (Scalar(tx, "SELECT 1 FROM Customers WHERE CustomerId = @Id AND IsArchived = 0", P("@Id", SqlDbType.Int, customerId)) is null)
            throw new InvalidOperationException("This customer was archived. A Manager can restore them from the Archive page.");

        // Deduct only if the customer still has enough points.
        int updated = Execute(tx, "UPDATE Customers SET LoyaltyPoints = LoyaltyPoints - @Points WHERE CustomerId = @Id AND IsArchived = 0 AND LoyaltyPoints >= @Points",
            P("@Points", SqlDbType.Int, points), P("@Id", SqlDbType.Int, customerId));
        if (updated == 0) throw new InvalidOperationException("The customer doesn't have enough points for this.");

        string code = OrderRules.NewCode("RD");
        Execute(tx, """
            INSERT INTO RewardRedemptions (CustomerId, RewardId, PromotionId, PointsRedeemed, RedemptionCode, ProcessedByUserId)
            VALUES (@CustomerId, @RewardId, @PromotionId, @Points, @Code, @UserId)
            """,
            P("@CustomerId", SqlDbType.Int, customerId), P("@RewardId", SqlDbType.Int, kind == "Reward" ? itemId : null),
            P("@PromotionId", SqlDbType.Int, kind == "Promo" ? itemId : null), P("@Points", SqlDbType.Int, points),
            P("@Code", SqlDbType.NVarChar, code, 20), P("@UserId", SqlDbType.Int, processedByUserId));
        int remaining = Convert.ToInt32(Scalar(tx, "SELECT LoyaltyPoints FROM Customers WHERE CustomerId = @Id", P("@Id", SqlDbType.Int, customerId)));
        tx.Commit();
        return (code, remaining);
    }
}
