using MediatR;
using QuickShop.Application.Products.Dtos;

namespace QuickShop.Application.Products.Queries.GetProductBySlug;

public record GetProductBySlugQuery(string Slug) : IRequest<ProductDetailDto>;