using MediatR;
using QuickShop.Application.Cart.Dtos;

namespace QuickShop.Application.Cart.Commands.AddCartItem;

public record AddCartItemCommand(Guid ProductId, int Quantity, string? SessionId) : IRequest<CartDto>;