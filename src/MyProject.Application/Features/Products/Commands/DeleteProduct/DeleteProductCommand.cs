using MediatR;

namespace MyProject.Application.Features.Products.Commands.DeleteProduct;

/// <summary>Deletes (soft-deletes) a product.</summary>
public sealed record DeleteProductCommand(Guid Id) : IRequest;
