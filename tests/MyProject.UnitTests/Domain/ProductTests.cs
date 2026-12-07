using MyProject.Domain.Common;
using MyProject.Domain.Entities;
using MyProject.Domain.Enums;
using MyProject.Domain.Events;

namespace MyProject.UnitTests.Domain;

public sealed class ProductTests
{
    [Fact]
    public void Create_normalizes_input_and_raises_ProductCreatedEvent()
    {
        var product = Product.Create("  Desk  ", "  ", " dsk-1 ", 10m, 3);

        product.Name.Should().Be("Desk");
        product.Description.Should().BeNull();
        product.Sku.Should().Be("DSK-1");
        product.Status.Should().Be(ProductStatus.Active);
        product.Id.Should().NotBeEmpty();
        product.DomainEvents.Should().ContainSingle()
            .Which.Should().Be(new ProductCreatedEvent(product.Id, "DSK-1"));
    }

    [Theory]
    [InlineData("", "SKU-1", 1, 1, "name")]
    [InlineData("Desk", "", 1, 1, "SKU")]
    [InlineData("Desk", "SKU-1", -1, 1, "price")]
    [InlineData("Desk", "SKU-1", 1, -1, "Stock")]
    public void Create_with_invalid_values_throws_DomainException(
        string name, string sku, decimal price, int stock, string expectedMessagePart)
    {
        var act = () => Product.Create(name, null, sku, price, stock);

        act.Should().Throw<DomainException>().WithMessage($"*{expectedMessagePart}*");
    }

    [Fact]
    public void Update_changes_details_and_status()
    {
        var product = Product.Create("Desk", null, "SKU-1", 10m, 1);

        product.Update("Chair", "Comfy", 20m, 5, ProductStatus.Discontinued);

        product.Name.Should().Be("Chair");
        product.Description.Should().Be("Comfy");
        product.Price.Should().Be(20m);
        product.StockQuantity.Should().Be(5);
        product.Status.Should().Be(ProductStatus.Discontinued);
    }

    [Fact]
    public void Update_with_undefined_status_throws_DomainException()
    {
        var product = Product.Create("Desk", null, "SKU-1", 10m, 1);

        var act = () => product.Update("Desk", null, 10m, 1, (ProductStatus)99);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkAsDeleted_and_Restore_toggle_soft_delete_state()
    {
        var product = Product.Create("Desk", null, "SKU-1", 10m, 1);
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        product.MarkAsDeleted(now, "user-1");
        product.IsDeleted.Should().BeTrue();
        product.DeletedAt.Should().Be(now);
        product.DeletedBy.Should().Be("user-1");

        product.Restore();
        product.IsDeleted.Should().BeFalse();
        product.DeletedAt.Should().BeNull();
        product.DeletedBy.Should().BeNull();
    }
}
