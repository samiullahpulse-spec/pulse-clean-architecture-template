using System.Linq.Expressions;
using MyProject.Domain.Entities;

namespace MyProject.Application.Features.Products.Queries.GetProducts;

/// <summary>Whitelist of fields a client may sort products by.</summary>
internal static class ProductSortFields
{
    public static readonly IReadOnlyDictionary<string, Expression<Func<Product, object>>> Map =
        new Dictionary<string, Expression<Func<Product, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = p => p.Name,
            ["sku"] = p => p.Sku,
            ["price"] = p => p.Price,
            ["stockQuantity"] = p => p.StockQuantity,
            ["createdAt"] = p => p.CreatedAt,
        };

    public static readonly Expression<Func<Product, object>> Default = p => p.CreatedAt;
}
