using MediatR;
using QuickShop.Application.Auth.Dtos;

namespace QuickShop.Application.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery : IRequest<UserDto>;