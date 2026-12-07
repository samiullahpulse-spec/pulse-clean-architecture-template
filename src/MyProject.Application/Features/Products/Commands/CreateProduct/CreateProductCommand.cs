using MediatR;
using MyProject.Application.DTOs.Products;

namespace MyProject.Application.Features.Products.Commands.CreateProduct;

/// <summary>Creates a new product.</summary>
public sealed record CreateProductCommand(
    string Name,
    string? Description,
    string Sku,
    decimal Price,
    int StockQuantity) : IRequest<ProductDto>;
