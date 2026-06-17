namespace QuickShop.Application.Cart.Dtos;

public record CartDto(Guid Id, IReadOnlyList<CartItemDto> Items, decimal TotalAmount);

public record CartItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string? ProductImageUrl,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);