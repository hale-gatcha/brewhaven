using BrewHaven.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BrewHaven.Api.Controllers;

/// <summary>Branches of the shop in the X-Tenant header.</summary>
[ApiController]
[Route("api/branches")]
public sealed class BranchesController : ControllerBase
{
    private readonly BranchRepository repository = new();

    /// <summary>All branches with manager, user count and status.</summary>
    [HttpGet]
    public IActionResult GetAll() => Ok(repository.GetList().ToRows());

    /// <summary>One branch.</summary>
    [HttpGet("{id:int}")]
    public IActionResult Get(int id) => repository.GetById(id) is { } branch ? Ok(branch) : NotFound();
}
