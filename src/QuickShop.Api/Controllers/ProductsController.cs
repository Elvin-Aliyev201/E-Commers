using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickShop.Application.Products.Commands.CreateProduct;
using QuickShop.Application.Products.Queries.GetProductBySlug;
using QuickShop.Application.Products.Queries.GetProducts;

namespace QuickShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] GetProductsQuery query)
        => Ok(await _mediator.Send(query).ConfigureAwait(false));

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
        => Ok(await _mediator.Send(new GetProductBySlugQuery(slug)).ConfigureAwait(false));

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var id = await _mediator.Send(command).ConfigureAwait(false);
        return CreatedAtAction(nameof(GetBySlug), new { slug = command.Slug }, new { id });
    }
}