using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Domain.Entities;

namespace QuickShop.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == request.CategoryId, cancellationToken)
            .ConfigureAwait(false);

        if (!categoryExists)
            throw new NotFoundException(nameof(Category), request.CategoryId);

        var product = new Product
        {
            Name = request.Name,
            Slug = request.Slug.ToLowerInvariant(),
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId
        };

        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            product.Images.Add(new ProductImage
            {
                Url = request.ImageUrl,
                IsPrimary = true,
                SortOrder = 0
            });
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return product.Id;
    }
}