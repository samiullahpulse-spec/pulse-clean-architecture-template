using FluentValidation;
using MyProject.Application.Common.Models;

namespace MyProject.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryValidator : PagedQueryValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
        : base(ProductSortFields.Map.Keys.ToArray())
    {
        RuleFor(q => q.Status).IsInEnum().When(q => q.Status.HasValue);
    }
}
