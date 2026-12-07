using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Mappings;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(IRepository<Product> repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        product.Update(
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.Status);

        // The entity is tracked: no repository.Update call needed.
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToDto();
    }
}
