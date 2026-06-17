using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Cart.Dtos;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Domain.Entities;

namespace QuickShop.Application.Cart.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCartQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await FindOrCreateCartAsync(request.SessionId, cancellationToken).ConfigureAwait(false);

        var items = cart.Items.Select(i => new CartItemDto(
            i.Id,
            i.ProductId,
            i.Product.Name,
            i.Product.Images.FirstOrDefault(img => img.IsPrimary)?.Url,
            i.Quantity,
            i.UnitPrice,
            i.UnitPrice * i.Quantity)).ToList();

        return new CartDto(cart.Id, items, items.Sum(i => i.LineTotal));
    }

    private async Task<Domain.Entities.Cart> FindOrCreateCartAsync(string? sessionId, CancellationToken cancellationToken)
    {
        Domain.Entities.Cart? cart = null;

        if (_currentUser.UserId.HasValue)
        {
            cart = await _context.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(c => c.UserId == _currentUser.UserId, cancellationToken)
                .ConfigureAwait(false);
        }
        else if (!string.IsNullOrWhiteSpace(sessionId))
        {
            cart = await _context.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(c => c.SessionId == sessionId, cancellationToken)
                .ConfigureAwait(false);
        }

        if (cart is not null)
            return cart;

        cart = new Domain.Entities.Cart
        {
            UserId = _currentUser.UserId,
            SessionId = _currentUser.UserId.HasValue ? null : sessionId
        };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return cart;
    }
}