using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>Read-only reports for the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly ReportRepository repository = new();

    /// <summary>Sales, Orders, Customer Feedback or Branch Summary for a date range (branchId 0 = all branches).</summary>
    [HttpGet("{type}")]
    public IActionResult Get(string type, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] int branchId = 0)
    {
        string? match = ReportRepository.ReportTypes.FirstOrDefault(t => t.Replace(" ", "").Equals(type.Replace("-", "").Replace(" ", ""), StringComparison.OrdinalIgnoreCase));
        if (match is null) return BadRequest(new { error = "Report type must be one of: " + string.Join(", ", ReportRepository.ReportTypes) });
        DateTime start = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), end = to ?? DateTime.Today;
        if (end < start) return BadRequest(new { error = "'to' must be on or after 'from'." });
        return Ok(new { Report = match, From = start.Date, To = end.Date, BranchId = branchId, Rows = repository.GetReport(match, branchId, start, end).ToRows() });
    }

    /// <summary>View Sales: Daily (days of the month), Weekly (weeks of the month) or Monthly (months of the year) with top items and promo usage.</summary>
    [HttpGet("sales-by-period")]
    public IActionResult SalesByPeriod([FromQuery] string period = "Daily", [FromQuery] DateTime? date = null, [FromQuery] int branchId = 0)
    {
        if (period is not ("Daily" or "Weekly" or "Monthly")) return BadRequest(new { error = "period must be Daily, Weekly or Monthly." });
        var (start, end, label) = ReportRepository.SalesRange(period, date ?? DateTime.Today);
        return Ok(new
        {
            Period = period, Label = label, BranchId = branchId,
            Sales = repository.GetSalesByPeriod(period, start, end, branchId).ToRows(),
            TopItems = repository.GetTopItems(start, end, branchId).ToRows(),
            PromoUsage = repository.GetPromoUsage(start, end, branchId).ToRows(),
        });
    }
}
