using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Categories.Dtos;
using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Application.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cache;

    public GetCategoriesQueryHandler(IApplicationDbContext context, ICacheService cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        const string cacheKey = "categories:active";
        var cached = await _cache.GetAsync<List<CategoryDto>>(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
            return cached;

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.Description))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await _cache.SetAsync(cacheKey, categories, TimeSpan.FromMinutes(10), cancellationToken)
            .ConfigureAwait(false);

        return categories;
    }
}