using MediatR;
using QuickShop.Application.Auth.Dtos;

namespace QuickShop.Application.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponseDto>;