using System.Linq.Expressions;
using MyProject.Application.DTOs.Products;
using MyProject.Domain.Entities;

namespace MyProject.Application.Mappings;

/// <summary>
/// Explicit, compile-time-checked mappings (no AutoMapper — see README "Architectural decisions").
/// </summary>
public static class ProductMappings
{
    /// <summary>
    /// Expression used by query handlers so EF Core translates the mapping to SQL
    /// and only the needed columns are read.
    /// </summary>
    public static readonly Expression<Func<Product, ProductDto>> Projection = p => new ProductDto(
        p.Id,
        p.Name,
        p.Description,
        p.Sku,
        p.Price,
        p.StockQuantity,
        p.Status,
        p.CreatedAt,
        p.ModifiedAt);

    /// <summary>In-memory mapping for entities already loaded (command handlers).</summary>
    public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Sku,
        product.Price,
        product.StockQuantity,
        product.Status,
        product.CreatedAt,
        product.ModifiedAt);
}
