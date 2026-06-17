using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Cart.Dtos;
using QuickShop.Application.Cart.Queries.GetCart;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Application.Cart.Commands.AddCartItem;

public class AddCartItemCommandHandler : IRequestHandler<AddCartItemCommand, CartDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IMediator _mediator;

    public AddCartItemCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IMediator mediator)
    {
        _context = context;
        _currentUser = currentUser;
        _mediator = mediator;
    }

    public async Task<CartDto> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.IsActive, cancellationToken)
            .ConfigureAwait(false);

        if (product is null)
            throw new NotFoundException(nameof(Domain.Entities.Product), request.ProductId);

        if (product.StockQuantity < request.Quantity)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["Quantity"] = ["Insufficient stock."]
            });

        var cart = await GetOrCreateCartAsync(request.SessionId, cancellationToken).ConfigureAwait(false);
        cart.AddOrUpdateItem(product.Id, request.Quantity, product.Price);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return await _mediator.Send(new GetCartQuery(request.SessionId), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Domain.Entities.Cart> GetOrCreateCartAsync(string? sessionId, CancellationToken cancellationToken)
    {
        Domain.Entities.Cart? cart = null;

        if (_currentUser.UserId.HasValue)
        {
            cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == _currentUser.UserId, cancellationToken)
                .ConfigureAwait(false);
        }
        else if (!string.IsNullOrWhiteSpace(sessionId))
        {
            cart = await _context.Carts
                .Include(c => c.Items)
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