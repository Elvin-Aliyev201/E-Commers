using MediatR;
using QuickShop.Application.Categories.Dtos;

namespace QuickShop.Application.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;