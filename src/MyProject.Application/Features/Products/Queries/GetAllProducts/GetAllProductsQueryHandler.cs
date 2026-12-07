using MediatR;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Mappings;
using MyProject.Domain.Enums;

namespace MyProject.Application.Features.Products.Queries.GetAllProducts;

public sealed class GetAllProductsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await context.Products
            .AsNoTracking()
            .Where(p => p.Status == ProductStatus.Active)
            .OrderBy(p => p.Name)
            .Select(ProductMappings.Projection)
            .ToListAsync(cancellationToken);
    }
}
