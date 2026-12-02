using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>The shops (tenants) listed in MasterCRM. Use a shop's code in the X-Tenant header for every other call.</summary>
[ApiController]
[Route("api/tenants")]
public sealed class TenantsController : ControllerBase
{
    /// <summary>Active shops (code and name only; database logins are never returned).</summary>
    [HttpGet]
    public IActionResult GetAll() =>
        Ok(new TenantRepository().GetActiveTenants().Select(t => new { t.TenantCode, t.ShopName }));
}
