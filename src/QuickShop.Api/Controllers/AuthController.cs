using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickShop.Application.Auth.Commands.Login;
using QuickShop.Application.Auth.Commands.RefreshToken;
using QuickShop.Application.Auth.Commands.Register;
using QuickShop.Application.Auth.Commands.RevokeToken;
using QuickShop.Application.Auth.Queries.GetCurrentUser;

namespace QuickShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        => Ok(await _mediator.Send(command).ConfigureAwait(false));

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
        => Ok(await _mediator.Send(command).ConfigureAwait(false));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
        => Ok(await _mediator.Send(command).ConfigureAwait(false));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RevokeTokenCommand command)
    {
        await _mediator.Send(command).ConfigureAwait(false);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
        => Ok(await _mediator.Send(new GetCurrentUserQuery()).ConfigureAwait(false));
}