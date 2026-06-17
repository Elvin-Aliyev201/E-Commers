using QuickShop.Domain.Common;

namespace QuickShop.Domain.Entities;

public class Cart : AuditableEntity
{
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public string? SessionId { get; set; }

    public ICollection<CartItem> Items { get; set; } = [];

    public void AddOrUpdateItem(Guid productId, int quantity, decimal unitPrice)
    {
        var existing = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.Quantity += quantity;
            existing.UnitPrice = unitPrice;
        }
        else
        {
            Items.Add(new CartItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice
            });
        }

        UpdatedAt = DateTime.UtcNow;
    }
}