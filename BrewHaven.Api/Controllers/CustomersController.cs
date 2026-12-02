using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>Walk-in customers of the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly CustomerRepository repository = new();

    /// <summary>Active customers, newest first.</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetList().ToRows());

    /// <summary>One customer with loyalty points.</summary>
    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => repository.GetById(id) is { } customer ? Ok(customer) : NotFound();

    /// <summary>A customer's past orders.</summary>
    [HttpGet("{id:int}/orders")]
    public IActionResult GetOrders(int id) => Ok(repository.GetOrderHistory(id).ToRows());
}
