using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Application.Products.Dtos;

namespace QuickShop.Application.Products.Queries.GetProductBySlug;

public class GetProductBySlugQueryHandler : IRequestHandler<GetProductBySlugQuery, ProductDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetProductBySlugQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDetailDto> Handle(GetProductBySlugQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Slug == request.Slug && p.IsActive, cancellationToken)
            .ConfigureAwait(false);

        if (product is null)
            throw new NotFoundException(nameof(Domain.Entities.Product), request.Slug);

        return new ProductDetailDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.CategoryId,
            product.Category.Name,
            product.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => new ProductImageDto(i.Id, i.Url, i.IsPrimary, i.SortOrder))
                .ToList());
    }
}