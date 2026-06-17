using MediatR;
using QuickShop.Application.Cart.Dtos;

namespace QuickShop.Application.Cart.Queries.GetCart;

public record GetCartQuery(string? SessionId) : IRequest<CartDto>;