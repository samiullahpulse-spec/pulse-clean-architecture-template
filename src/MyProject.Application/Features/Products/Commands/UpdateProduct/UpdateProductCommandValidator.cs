using FluentValidation;
using MyProject.Domain.Entities;

namespace MyProject.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();

        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(Product.NameMaxLength);

        RuleFor(c => c.Description)
            .MaximumLength(Product.DescriptionMaxLength);

        RuleFor(c => c.Price)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(18, 2, ignoreTrailingZeros: true);

        RuleFor(c => c.StockQuantity)
            .GreaterThanOrEqualTo(0);

        RuleFor(c => c.Status).IsInEnum();
    }
}
