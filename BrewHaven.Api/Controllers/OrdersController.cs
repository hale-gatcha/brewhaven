using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>Orders of the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    /// <summary>One order: header, items, payment and points.</summary>
    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var o = new OrderRepository().Load(id);
        if (o is null) return NotFound();
        return Ok(new
        {
            o.OrderId, o.OrderDate, o.BranchName, o.CustomerName, o.CustomerCode, o.StaffName, o.OrderType, o.TableNumber, o.Status,
            o.Subtotal, o.Discount, o.Total, o.PointsEarned, o.PromotionName, o.RedemptionNote, o.Payment,
            Items = o.Items.ToRows(),
        });
    }
}
