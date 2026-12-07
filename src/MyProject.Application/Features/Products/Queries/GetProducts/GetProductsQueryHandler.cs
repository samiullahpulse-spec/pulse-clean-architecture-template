using MediatR;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Extensions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Mappings;

namespace MyProject.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        if (request.Status.HasValue)
        {
            query = query.Where(p => p.Status == request.Status.Value);
        }

        return query
            .ApplySorting(request.SortBy, request.SortDescending, ProductSortFields.Map, ProductSortFields.Default)
            .ThenBy(p => p.Id) // stable ordering across pages
            .Select(ProductMappings.Projection)
            .ToPagedResultAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
