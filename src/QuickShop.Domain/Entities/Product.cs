using QuickShop.Domain.Common;
using QuickShop.Domain.Exceptions;

namespace QuickShop.Domain.Entities;

public class Product : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public bool IsActive { get; set; } = true;

    public ICollection<ProductImage> Images { get; set; } = [];

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (StockQuantity < quantity)
            throw new DomainException("Insufficient stock.");

        StockQuantity -= quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}