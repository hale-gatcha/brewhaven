using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Subscription plans and their terms & conditions.</summary>
public sealed class SubscriptionRepository
{
    /// <summary>Plans with a one-line terms preview (for the Subscription and T&amp;C grid).</summary>
    public DataTable GetList() => Query("""
        SELECT SubscriptionId, Name,
               REPLACE(REPLACE(CASE WHEN LEN(TermsAndConditions) > 90 THEN LEFT(TermsAndConditions, 90) + '...' ELSE TermsAndConditions END,
                       CHAR(13), ' '), CHAR(10), ' ') AS TermsPreview,
               TermsAndConditions, MonthlyPrice, StartsAt, EndsAt,
               CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
        FROM Subscriptions
        WHERE IsArchived = 0
        ORDER BY Name
        """);

    /// <summary>Active plans (id / name) for dropdowns.</summary>
    public DataTable GetActiveLookup() =>
        Query("SELECT SubscriptionId, Name FROM Subscriptions WHERE IsActive = 1 AND IsArchived = 0 ORDER BY Name");

    public Subscription? GetById(int subscriptionId)
    {
        DataTable t = Query("SELECT SubscriptionId, Name, TermsAndConditions, MonthlyPrice, StartsAt, EndsAt, IsActive FROM Subscriptions WHERE SubscriptionId = @Id AND IsArchived = 0",
            P("@Id", SqlDbType.Int, subscriptionId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new Subscription
        {
            SubscriptionId = (int)r["SubscriptionId"], Name = (string)r["Name"], TermsAndConditions = (string)r["TermsAndConditions"],
            MonthlyPrice = (decimal)r["MonthlyPrice"], StartsAt = (DateTime)r["StartsAt"], EndsAt = (DateTime)r["EndsAt"], IsActive = (bool)r["IsActive"],
        };
    }

    public bool NameExists(string name, int excludeSubscriptionId) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Subscriptions WHERE Name = @Name AND SubscriptionId <> @Id AND IsArchived = 0",
            P("@Name", SqlDbType.NVarChar, name, 100), P("@Id", SqlDbType.Int, excludeSubscriptionId))) > 0;

    public void Insert(Subscription s) => Execute("""
        INSERT INTO Subscriptions (Name, TermsAndConditions, MonthlyPrice, StartsAt, EndsAt, IsActive)
        VALUES (@Name, @Terms, @Price, @StartsAt, @EndsAt, @IsActive)
        """, Params(s));

    /// <summary>Returns false when the plan no longer exists.</summary>
    public bool Update(Subscription s) => Execute("""
        UPDATE Subscriptions SET Name = @Name, TermsAndConditions = @Terms, MonthlyPrice = @Price,
               StartsAt = @StartsAt, EndsAt = @EndsAt, IsActive = @IsActive
        WHERE SubscriptionId = @Id AND IsArchived = 0
        """, [.. Params(s), P("@Id", SqlDbType.Int, s.SubscriptionId)]) > 0;

    private static Microsoft.Data.SqlClient.SqlParameter[] Params(Subscription s) =>
    [
        P("@Name", SqlDbType.NVarChar, s.Name, 100),
        P("@Terms", SqlDbType.NVarChar, s.TermsAndConditions, -1),
        P("@Price", SqlDbType.Decimal, s.MonthlyPrice),
        P("@StartsAt", SqlDbType.Date, s.StartsAt.Date),
        P("@EndsAt", SqlDbType.Date, s.EndsAt.Date),
        P("@IsActive", SqlDbType.Bit, s.IsActive),
    ];

    /// <summary>Archives a plan (Super Admin / Admin). Returns false when it was already archived or no longer exists.</summary>
    public bool Archive(int subscriptionId, string? reason)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.SuperAdmin, RoleGuard.Admin);
        return Execute("""
            UPDATE Subscriptions SET IsArchived = 1, ArchivedAt = @Now, ArchivedBy = @UserId, ArchiveReason = @Reason
            WHERE SubscriptionId = @Id AND IsArchived = 0
            """, ArchiveParams(subscriptionId, user.UserId, reason)) > 0;
    }
}
