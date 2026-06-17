using MediatR;
using QuickShop.Application.Orders.Dtos;

namespace QuickShop.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    string Street,
    string City,
    string PostalCode,
    string Country,
    string? SessionId) : IRequest<OrderDetailDto>;