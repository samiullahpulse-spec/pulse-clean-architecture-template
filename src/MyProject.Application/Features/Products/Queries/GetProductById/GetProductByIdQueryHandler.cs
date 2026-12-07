using MediatR;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Mappings;
using MyProject.Domain.Entities;

namespace MyProject.Application.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(ProductMappings.Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);
    }
}
