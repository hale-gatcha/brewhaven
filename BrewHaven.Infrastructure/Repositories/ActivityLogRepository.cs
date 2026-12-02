using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>ActivityLog table: system events shown on the Super Admin dashboard and the Activity Log page.</summary>
public sealed class ActivityLogRepository
{
    public void Insert(string activityType, string description, int? userId, int? branchId) => Execute("""
        INSERT INTO ActivityLog (ActivityType, Description, UserId, BranchId, CreatedAt)
        VALUES (@Type, @Description, @UserId, @BranchId, @CreatedAt)
        """,
        P("@Type", SqlDbType.NVarChar, activityType, 40),
        P("@Description", SqlDbType.NVarChar, description.Length > 300 ? description[..300] : description, 300),
        P("@UserId", SqlDbType.Int, userId),
        P("@BranchId", SqlDbType.Int, branchId),
        P("@CreatedAt", SqlDbType.DateTime2, DateTime.Now));   // local time, like Feedback and Orders

    /// <summary>Activity Log page: entries from <paramref name="from"/> to <paramref name="to"/> (both inclusive, whole days), newest first.</summary>
    public DataTable GetLog(DateTime from, DateTime to) => Query("""
        SELECT TOP (2000) a.Id, a.CreatedAt AS [Date], a.ActivityType AS Activity, a.Description,
               ISNULL(u.FullName, '-') AS [User], ISNULL(b.BranchName, '-') AS Branch
        FROM ActivityLog a
        LEFT JOIN Users u ON u.UserId = a.UserId
        LEFT JOIN Branches b ON b.BranchId = a.BranchId
        WHERE a.CreatedAt >= @From AND a.CreatedAt < @To
        ORDER BY a.CreatedAt DESC, a.Id DESC
        """, P("@From", SqlDbType.DateTime2, from.Date), P("@To", SqlDbType.DateTime2, to.Date.AddDays(1)));
}
