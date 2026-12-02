using BrewHaven.Infrastructure.Data;
using BrewHaven.Infrastructure.Repositories;

namespace BrewHaven.Api;

/// <summary>
/// Multi-tenant routing: every /api request except /api/tenants must send the shop code in the X-Tenant header.
/// The shop is looked up in MasterCRM and used as the database for that request only.
/// </summary>
public sealed class TenantMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Tenant";

    public async Task InvokeAsync(HttpContext context)
    {
        string path = context.Request.Path.Value ?? "";
        if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/api/tenants", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }
        string code = context.Request.Headers[HeaderName].ToString().Trim();
        if (code.Length == 0)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = $"Send the shop code in the {HeaderName} header (see GET /api/tenants)." });
            return;
        }
        var tenant = new TenantRepository().GetByCode(code);
        if (tenant is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = $"No active shop with code '{code}'." });
            return;
        }
        using (DbHelper.BeginTenantScope(tenant))
            await next(context);
    }
}
