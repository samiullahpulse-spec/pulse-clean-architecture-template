using MediatR;
using MyProject.Application.DTOs.Products;
using MyProject.Domain.Enums;

namespace MyProject.Application.Features.Products.Commands.UpdateProduct;

/// <summary>Updates an existing product. The SKU is immutable.</summary>
public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    ProductStatus Status) : IRequest<ProductDto>
{
    public static UpdateProductCommand From(Guid id, UpdateProductRequest request) => new(
        id,
        request.Name,
        request.Description,
        request.Price,
        request.StockQuantity,
        request.Status);
}
