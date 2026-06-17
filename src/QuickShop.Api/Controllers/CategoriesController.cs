using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickShop.Application.Categories.Commands.CreateCategory;
using QuickShop.Application.Categories.Queries.GetCategories;

namespace QuickShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
        => Ok(await _mediator.Send(new GetCategoriesQuery()).ConfigureAwait(false));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
    {
        var id = await _mediator.Send(command).ConfigureAwait(false);
        return Created($"/api/categories/{id}", new { id });
    }
}