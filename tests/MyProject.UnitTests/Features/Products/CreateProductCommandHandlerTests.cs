using System.Linq.Expressions;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Features.Products.Commands.CreateProduct;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.UnitTests.Features.Products;

public sealed class CreateProductCommandHandlerTests
{
    private readonly Mock<IRepository<Product>> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _handler = new CreateProductCommandHandler(_repository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_adds_product_saves_and_returns_dto()
    {
        _repository
            .Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var command = new CreateProductCommand("Desk", "Oak desk", "dsk-1", 199.99m, 4);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Desk");
        result.Sku.Should().Be("DSK-1");
        result.Price.Should().Be(199.99m);

        _repository.Verify(
            r => r.AddAsync(It.Is<Product>(p => p.Id == result.Id), It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_with_existing_sku_throws_ConflictException_and_does_not_save()
    {
        _repository
            .Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _handler.Handle(new CreateProductCommand("Desk", null, "DSK-1", 1m, 1), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _repository.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
