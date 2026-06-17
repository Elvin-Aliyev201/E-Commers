using QuickShop.Domain.Entities;
using QuickShop.Domain.Exceptions;

namespace QuickShop.Domain.UnitTests;

public class ProductTests
{
    [Fact]
    public void ReduceStock_DecreasesQuantity()
    {
        var product = new Product { StockQuantity = 10 };
        product.ReduceStock(3);
        Assert.Equal(7, product.StockQuantity);
    }

    [Fact]
    public void ReduceStock_ThrowsWhenInsufficientStock()
    {
        var product = new Product { StockQuantity = 2 };
        Assert.Throws<DomainException>(() => product.ReduceStock(5));
    }
}