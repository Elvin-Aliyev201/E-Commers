using MediatR;

namespace QuickShop.Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string Slug,
    string? Description) : IRequest<Guid>;