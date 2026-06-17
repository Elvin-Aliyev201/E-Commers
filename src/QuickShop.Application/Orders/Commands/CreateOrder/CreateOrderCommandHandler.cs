using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Application.Orders.Dtos;
using QuickShop.Domain.Entities;
using QuickShop.Domain.Enums;

namespace QuickShop.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateOrderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<OrderDetailDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            throw new UnauthorizedException("Authentication required to place an order.");

        var cart = await _context.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == _currentUser.UserId, cancellationToken)
            .ConfigureAwait(false);

        if (cart is null || cart.Items.Count == 0)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["Cart"] = ["Cart is empty."]
            });

        foreach (var item in cart.Items)
        {
            if (item.Product.StockQuantity < item.Quantity)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    ["Stock"] = [$"Insufficient stock for {item.Product.Name}."]
                });
        }

        var address = new Address
        {
            UserId = _currentUser.UserId.Value,
            Street = request.Street,
            City = request.City,
            PostalCode = request.PostalCode,
            Country = request.Country,
            IsDefault = false
        };

        _context.Addresses.Add(address);

        var order = new Order
        {
            OrderNumber = $"QS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}",
            UserId = _currentUser.UserId.Value,
            Status = OrderStatus.Confirmed,
            PaymentStatus = PaymentStatus.Paid,
            ShippingAddress = address
        };

        decimal total = 0;
        foreach (var item in cart.Items)
        {
            item.Product.ReduceStock(item.Quantity);
            var lineTotal = item.UnitPrice * item.Quantity;
            total += lineTotal;

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        order.TotalAmount = total;
        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart.Items);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new OrderDetailDto(
            order.Id,
            order.OrderNumber,
            order.Status,
            order.PaymentStatus,
            order.TotalAmount,
            order.CreatedAt,
            new ShippingAddressDto(address.Street, address.City, address.PostalCode, address.Country),
            order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal)).ToList());
    }
}