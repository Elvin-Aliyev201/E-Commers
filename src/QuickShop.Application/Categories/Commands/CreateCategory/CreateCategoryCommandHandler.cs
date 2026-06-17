using MediatR;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Domain.Entities;

namespace QuickShop.Application.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cache;

    public CreateCategoryCommandHandler(IApplicationDbContext context, ICacheService cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Name,
            Slug = request.Slug.ToLowerInvariant(),
            Description = request.Description
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await _cache.RemoveAsync("categories:active", cancellationToken).ConfigureAwait(false);

        return category.Id;
    }
}