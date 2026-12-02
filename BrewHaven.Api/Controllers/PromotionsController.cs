using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>Promotions of the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/promotions")]
public sealed class PromotionsController : ControllerBase
{
    /// <summary>All promotions with discount, branch and Active / Scheduled / Expired / Inactive status.</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(new PromotionRepository().GetList().ToRows());
}
