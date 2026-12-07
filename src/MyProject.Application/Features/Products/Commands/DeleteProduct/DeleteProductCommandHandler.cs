using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(IRepository<Product> repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        // Product implements ISoftDelete: the persistence layer turns this into an UPDATE.
        repository.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
