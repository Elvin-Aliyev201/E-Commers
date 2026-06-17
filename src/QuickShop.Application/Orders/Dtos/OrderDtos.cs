using QuickShop.Domain.Enums;

namespace QuickShop.Application.Orders.Dtos;

public record OrderListDto(
    Guid Id,
    string OrderNumber,
    OrderStatus Status,
    PaymentStatus PaymentStatus,
    decimal TotalAmount,
    DateTime CreatedAt);

public record OrderDetailDto(
    Guid Id,
    string OrderNumber,
    OrderStatus Status,
    PaymentStatus PaymentStatus,
    decimal TotalAmount,
    DateTime CreatedAt,
    ShippingAddressDto ShippingAddress,
    IReadOnlyList<OrderItemDto> Items);

public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record ShippingAddressDto(
    string Street,
    string City,
    string PostalCode,
    string Country);