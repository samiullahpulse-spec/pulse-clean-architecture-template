using MyProject.Domain.Enums;

namespace MyProject.Application.DTOs.Products;

/// <summary>Product as returned by the API.</summary>
public sealed record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    string Sku,
    decimal Price,
    int StockQuantity,
    ProductStatus Status,
    DateTime CreatedAt,
    DateTime? ModifiedAt);
