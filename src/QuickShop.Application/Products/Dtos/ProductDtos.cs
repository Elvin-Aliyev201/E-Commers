namespace QuickShop.Application.Products.Dtos;

public record ProductListDto(
    Guid Id,
    string Name,
    string Slug,
    decimal Price,
    int StockQuantity,
    string CategoryName,
    string? PrimaryImageUrl);

public record ProductDetailDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    string CategoryName,
    IReadOnlyList<ProductImageDto> Images);

public record ProductImageDto(Guid Id, string Url, bool IsPrimary, int SortOrder);