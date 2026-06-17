using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Domain.Entities;
using QuickShop.Domain.Enums;

namespace QuickShop.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await context.Database.MigrateAsync().ConfigureAwait(false);

        if (await context.Categories.AnyAsync().ConfigureAwait(false))
            return;

        var electronics = new Category { Name = "Electronics", Slug = "electronics", Description = "Electronic devices" };
        var clothing = new Category { Name = "Clothing", Slug = "clothing", Description = "Fashion and apparel" };
        var home = new Category { Name = "Home", Slug = "home", Description = "Home and living" };

        context.Categories.AddRange(electronics, clothing, home);

        var products = new List<Product>
        {
            new()
            {
                Name = "Wireless Headphones",
                Slug = "wireless-headphones",
                Description = "Premium noise-cancelling wireless headphones.",
                Price = 149.99m,
                StockQuantity = 50,
                Category = electronics,
                Images = [new ProductImage { Url = "https://picsum.photos/seed/headphones/400/400", IsPrimary = true, SortOrder = 0 }]
            },
            new()
            {
                Name = "Smart Watch",
                Slug = "smart-watch",
                Description = "Fitness tracking smart watch with heart rate monitor.",
                Price = 199.99m,
                StockQuantity = 30,
                Category = electronics,
                Images = [new ProductImage { Url = "https://picsum.photos/seed/watch/400/400", IsPrimary = true, SortOrder = 0 }]
            },
            new()
            {
                Name = "Classic T-Shirt",
                Slug = "classic-t-shirt",
                Description = "Comfortable cotton t-shirt available in multiple colors.",
                Price = 24.99m,
                StockQuantity = 100,
                Category = clothing,
                Images = [new ProductImage { Url = "https://picsum.photos/seed/tshirt/400/400", IsPrimary = true, SortOrder = 0 }]
            },
            new()
            {
                Name = "Desk Lamp",
                Slug = "desk-lamp",
                Description = "Modern LED desk lamp with adjustable brightness.",
                Price = 39.99m,
                StockQuantity = 45,
                Category = home,
                Images = [new ProductImage { Url = "https://picsum.photos/seed/lamp/400/400", IsPrimary = true, SortOrder = 0 }]
            }
        };

        context.Products.AddRange(products);

        var admin = new User
        {
            Email = "admin@quickshop.com",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            FirstName = "Admin",
            LastName = "User",
            Role = UserRole.Admin
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync().ConfigureAwait(false);
    }
}