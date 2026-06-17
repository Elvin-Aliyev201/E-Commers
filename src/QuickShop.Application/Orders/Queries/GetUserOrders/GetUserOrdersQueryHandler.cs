using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Application.Orders.Dtos;

namespace QuickShop.Application.Orders.Queries.GetUserOrders;

public class GetUserOrdersQueryHandler : IRequestHandler<GetUserOrdersQuery, IReadOnlyList<OrderListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetUserOrdersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<OrderListDto>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            throw new UnauthorizedException();

        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == _currentUser.UserId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderListDto(
                o.Id,
                o.OrderNumber,
                o.Status,
                o.PaymentStatus,
                o.TotalAmount,
                o.CreatedAt))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}