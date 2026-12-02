using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>The Activity Log page, on top of <see cref="ActivityLogRepository"/>.</summary>
public sealed class ActivityLogService
{
    private readonly ActivityLogRepository log = new();

    public DataTable GetLog(DateTime from, DateTime to) => log.GetLog(from, to);
}
