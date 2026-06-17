using MediatR;
using QuickShop.Application.Common.Models;
using QuickShop.Application.Products.Dtos;

namespace QuickShop.Application.Products.Queries.GetProducts;

public record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 12,
    Guid? CategoryId = null,
    string? Search = null) : IRequest<PaginatedList<ProductListDto>>;