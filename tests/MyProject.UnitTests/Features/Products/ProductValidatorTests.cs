using FluentValidation.TestHelper;
using MyProject.Application.Features.Products.Commands.CreateProduct;
using MyProject.Application.Features.Products.Queries.GetProducts;
using MyProject.Domain.Entities;

namespace MyProject.UnitTests.Features.Products;

public sealed class ProductValidatorTests
{
    private readonly CreateProductCommandValidator _createValidator = new();
    private readonly GetProductsQueryValidator _queryValidator = new();

    [Fact]
    public void Create_valid_command_has_no_errors()
    {
        var result = _createValidator.TestValidate(new CreateProductCommand("Desk", null, "DSK-1", 10.50m, 1));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Create_invalid_command_reports_each_field()
    {
        var command = new CreateProductCommand(
            Name: new string('x', Product.NameMaxLength + 1),
            Description: null,
            Sku: "bad sku!",
            Price: 1.999m,
            StockQuantity: -1);

        var result = _createValidator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Name);
        result.ShouldHaveValidationErrorFor(c => c.Sku);
        result.ShouldHaveValidationErrorFor(c => c.Price); // more than 2 decimals
        result.ShouldHaveValidationErrorFor(c => c.StockQuantity);
    }

    [Theory]
    [InlineData(0, 10, null)]
    [InlineData(1, 0, null)]
    [InlineData(1, 101, null)]
    [InlineData(1, 10, "password")]
    public void Paged_query_rejects_invalid_paging_and_unknown_sort_fields(int page, int size, string? sortBy)
    {
        var result = _queryValidator.TestValidate(new GetProductsQuery { PageNumber = page, PageSize = size, SortBy = sortBy });

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("name")]
    [InlineData("PRICE")]
    [InlineData("createdAt")]
    public void Paged_query_accepts_whitelisted_sort_fields_case_insensitively(string sortBy)
    {
        var result = _queryValidator.TestValidate(new GetProductsQuery { SortBy = sortBy });

        result.ShouldNotHaveAnyValidationErrors();
    }
}
