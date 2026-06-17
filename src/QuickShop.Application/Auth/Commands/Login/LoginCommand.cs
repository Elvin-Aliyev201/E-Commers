using MediatR;
using QuickShop.Application.Auth.Dtos;

namespace QuickShop.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;