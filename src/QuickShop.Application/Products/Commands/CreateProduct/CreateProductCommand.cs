using MediatR;

namespace QuickShop.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    string? ImageUrl) : IRequest<Guid>;