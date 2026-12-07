using MyProject.Domain.Enums;

namespace MyProject.Application.DTOs.Products;

/// <summary>Body of PUT /products/{id}. The id comes from the route.</summary>
public sealed record UpdateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    ProductStatus Status);
