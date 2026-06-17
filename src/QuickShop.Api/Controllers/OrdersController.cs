using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickShop.Application.Orders.Commands.CreateOrder;
using QuickShop.Application.Orders.Queries.GetUserOrders;

namespace QuickShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
        => Ok(await _mediator.Send(new GetUserOrdersQuery()).ConfigureAwait(false));

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
        => Ok(await _mediator.Send(command).ConfigureAwait(false));
}