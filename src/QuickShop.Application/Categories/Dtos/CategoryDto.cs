namespace QuickShop.Application.Categories.Dtos;

public record CategoryDto(Guid Id, string Name, string Slug, string? Description);