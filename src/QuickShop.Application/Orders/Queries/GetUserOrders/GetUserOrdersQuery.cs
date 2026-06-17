using MediatR;
using QuickShop.Application.Orders.Dtos;

namespace QuickShop.Application.Orders.Queries.GetUserOrders;

public record GetUserOrdersQuery : IRequest<IReadOnlyList<OrderListDto>>;