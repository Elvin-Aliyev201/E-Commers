using MediatR;
using QuickShop.Application.Auth.Dtos;

namespace QuickShop.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : IRequest<AuthResponseDto>;