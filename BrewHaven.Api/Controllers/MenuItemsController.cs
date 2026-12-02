using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>The menu of the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/menu-items")]
public sealed class MenuItemsController : ControllerBase
{
    /// <summary>All menu items (drinks and food) with price and availability.</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(new MenuItemRepository().GetAll());

    /// <summary>Menu items with the stock available at one branch (Stock is null when not stock-tracked).</summary>
    [HttpGet("stock/{branchId:int}")]
    public IActionResult GetWithStock(int branchId) => Ok(new OrderRepository().GetMenuWithStock(branchId).ToRows());
}
