using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Promotions (discount campaigns). Promotions are never removed: they are set Inactive instead.</summary>
public sealed class PromotionRepository
{
    /// <summary>Promotions with discount text, branch and Active / Scheduled / Expired / Inactive status.</summary>
    public DataTable GetList() => Query("""
        SELECT p.PromotionId, p.PromotionName AS Name, ISNULL(p.Description, '') AS Description,
               CASE WHEN p.DiscountType = 'Fixed' THEN 'PHP ' + CONVERT(nvarchar(20), ISNULL(p.DiscountValue, 0)) + ' off'
                    ELSE CONVERT(nvarchar(20), CAST(ISNULL(p.DiscountValue, p.DiscountPercent) AS decimal(5,2))) + '% off' END AS Discount,
               ISNULL(p.PointsRequired, 0) AS [Points Required], p.StartDate AS Starts, p.EndDate AS Ends,
               ISNULL(b.BranchName, 'All branches') AS Branch,
               CASE WHEN p.IsActive = 0 THEN 'Inactive'
                    WHEN p.EndDate < CAST(GETDATE() AS date) THEN 'Expired'
                    WHEN p.StartDate > CAST(GETDATE() AS date) THEN 'Scheduled'
                    ELSE 'Active' END AS Status
        FROM Promotions p LEFT JOIN Branches b ON b.BranchId = p.BranchId
        ORDER BY p.EndDate DESC, p.PromotionName
        """);

    public Promotion? GetById(int promotionId)
    {
        DataTable t = Query("""
            SELECT PromotionId, PromotionName, Description, DiscountPercent, StartDate, EndDate, IsActive, DiscountType, DiscountValue, PointsRequired, BranchId
            FROM Promotions WHERE PromotionId = @Id
            """, P("@Id", SqlDbType.Int, promotionId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new Promotion
        {
            PromotionId = (int)r["PromotionId"], PromotionName = (string)r["PromotionName"], Description = r["Description"] as string,
            DiscountPercent = (decimal)r["DiscountPercent"], StartDate = (DateTime)r["StartDate"], EndDate = (DateTime)r["EndDate"],
            IsActive = (bool)r["IsActive"], DiscountType = (string)r["DiscountType"], DiscountValue = r["DiscountValue"] as decimal?,
            PointsRequired = r["PointsRequired"] as int?, BranchId = r["BranchId"] as int?,
        };
    }

    public bool NameExists(string name, int excludePromotionId) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Promotions WHERE PromotionName = @Name AND PromotionId <> @Id",
            P("@Name", SqlDbType.NVarChar, name, 100), P("@Id", SqlDbType.Int, excludePromotionId))) > 0;

    public void Insert(Promotion p) => Execute("""
        INSERT INTO Promotions (PromotionName, Description, DiscountPercent, DiscountType, DiscountValue, PointsRequired, StartDate, EndDate, BranchId, IsActive)
        VALUES (@Name, @Description, @Percent, @Type, @Value, @Points, @Start, @End, @BranchId, @IsActive)
        """, Params(p));

    /// <summary>Returns false when the promotion no longer exists.</summary>
    public bool Update(Promotion p) => Execute("""
        UPDATE Promotions SET PromotionName = @Name, Description = @Description, DiscountPercent = @Percent, DiscountType = @Type,
               DiscountValue = @Value, PointsRequired = @Points, StartDate = @Start, EndDate = @End, BranchId = @BranchId, IsActive = @IsActive
        WHERE PromotionId = @Id
        """, [.. Params(p), P("@Id", SqlDbType.Int, p.PromotionId)]) > 0;

    private static SqlParameter[] Params(Promotion p) =>
    [
        P("@Name", SqlDbType.NVarChar, p.PromotionName, 100),
        P("@Description", SqlDbType.NVarChar, p.Description, 500),
        P("@Percent", SqlDbType.Decimal, p.DiscountPercent),
        P("@Type", SqlDbType.NVarChar, p.DiscountType, 10),
        P("@Value", SqlDbType.Decimal, p.DiscountValue),
        P("@Points", SqlDbType.Int, p.PointsRequired),
        P("@Start", SqlDbType.Date, p.StartDate.Date),
        P("@End", SqlDbType.Date, p.EndDate.Date),
        P("@BranchId", SqlDbType.Int, p.BranchId),
        P("@IsActive", SqlDbType.Bit, p.IsActive),
    ];
}
