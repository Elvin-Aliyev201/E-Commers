using MediatR;
using Microsoft.AspNetCore.Mvc;
using QuickShop.Application.Cart.Commands.AddCartItem;
using QuickShop.Application.Cart.Queries.GetCart;

namespace QuickShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart([FromHeader(Name = "X-Session-Id")] string? sessionId)
        => Ok(await _mediator.Send(new GetCartQuery(sessionId)).ConfigureAwait(false));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemRequest request,
        [FromHeader(Name = "X-Session-Id")] string? sessionId)
        => Ok(await _mediator.Send(new AddCartItemCommand(request.ProductId, request.Quantity, sessionId))
            .ConfigureAwait(false));
}

public record AddCartItemRequest(Guid ProductId, int Quantity);