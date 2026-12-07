using FluentValidation;
using MyProject.Domain.Entities;

namespace MyProject.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(Product.NameMaxLength);

        RuleFor(c => c.Description)
            .MaximumLength(Product.DescriptionMaxLength);

        RuleFor(c => c.Sku)
            .NotEmpty()
            .MaximumLength(Product.SkuMaxLength)
            .Matches("^[A-Za-z0-9-_]+$")
            .WithMessage("SKU may contain only letters, digits, '-' and '_'.");

        RuleFor(c => c.Price)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(18, 2, ignoreTrailingZeros: true);

        RuleFor(c => c.StockQuantity)
            .GreaterThanOrEqualTo(0);
    }
}
