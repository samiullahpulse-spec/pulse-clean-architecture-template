using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Mappings;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(IRepository<Product> repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var sku = Product.NormalizeSku(request.Sku);

        if (await repository.ExistsAsync(p => p.Sku == sku, cancellationToken))
        {
            throw new ConflictException($"A product with SKU '{sku}' already exists.");
        }

        var product = Product.Create(
            request.Name,
            request.Description,
            sku,
            request.Price,
            request.StockQuantity);

        await repository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }
}
