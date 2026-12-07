using MyProject.Application.Common.Exceptions;
using MyProject.Application.Features.Products.Commands.DeleteProduct;
using MyProject.Application.Features.Products.Commands.UpdateProduct;
using MyProject.Domain.Entities;
using MyProject.Domain.Enums;
using MyProject.Domain.Interfaces;

namespace MyProject.UnitTests.Features.Products;

public sealed class UpdateAndDeleteProductCommandHandlerTests
{
    private readonly Mock<IRepository<Product>> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Update_changes_tracked_product_and_saves()
    {
        var product = Product.Create("Desk", null, "DSK-1", 10m, 1);
        _repository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var handler = new UpdateProductCommandHandler(_repository.Object, _unitOfWork.Object);

        var result = await handler.Handle(
            new UpdateProductCommand(product.Id, "Desk XL", "Bigger", 15m, 2, ProductStatus.Active),
            CancellationToken.None);

        result.Name.Should().Be("Desk XL");
        result.Price.Should().Be(15m);
        product.Name.Should().Be("Desk XL");
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_unknown_product_throws_NotFoundException()
    {
        var handler = new UpdateProductCommandHandler(_repository.Object, _unitOfWork.Object);

        var act = () => handler.Handle(
            new UpdateProductCommand(Guid.NewGuid(), "Desk", null, 1m, 1, ProductStatus.Active),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Delete_removes_product_and_saves()
    {
        var product = Product.Create("Desk", null, "DSK-1", 10m, 1);
        _repository.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        var handler = new DeleteProductCommandHandler(_repository.Object, _unitOfWork.Object);

        await handler.Handle(new DeleteProductCommand(product.Id), CancellationToken.None);

        _repository.Verify(r => r.Remove(product), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_unknown_product_throws_NotFoundException()
    {
        var handler = new DeleteProductCommandHandler(_repository.Object, _unitOfWork.Object);

        var act = () => handler.Handle(new DeleteProductCommand(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
