using MediatR;
using MyProject.Application.DTOs.Products;

namespace MyProject.Application.Features.Products.Queries.GetAllProducts;

/// <summary>
/// Returns every active product, unpaged. Use only for small lookup lists (dropdowns);
/// prefer <see cref="GetProducts.GetProductsQuery"/> for anything that can grow.
/// </summary>
public sealed record GetAllProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
