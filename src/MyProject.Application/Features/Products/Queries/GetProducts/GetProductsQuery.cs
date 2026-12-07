using MediatR;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Products;
using MyProject.Domain.Enums;

namespace MyProject.Application.Features.Products.Queries.GetProducts;

/// <summary>
/// Paginated, filterable, sortable product list.
/// SearchTerm matches name or SKU. SortBy: name, sku, price, stockQuantity, createdAt.
/// </summary>
public sealed record GetProductsQuery : PagedQuery, IRequest<PagedResult<ProductDto>>
{
    /// <summary>Optional status filter.</summary>
    public ProductStatus? Status { get; init; }
}
