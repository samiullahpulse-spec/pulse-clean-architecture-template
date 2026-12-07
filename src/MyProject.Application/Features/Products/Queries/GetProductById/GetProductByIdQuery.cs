using MediatR;
using MyProject.Application.DTOs.Products;

namespace MyProject.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
