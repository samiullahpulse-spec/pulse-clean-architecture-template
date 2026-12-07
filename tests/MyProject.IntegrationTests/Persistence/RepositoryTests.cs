using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using MyProject.Application.Common.Models;
using MyProject.Domain.Entities;
using MyProject.Domain.Events;
using MyProject.Infrastructure.Persistence.Repositories;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Persistence;

public sealed class RepositoryTests : IAsyncLifetime
{
    private SqliteTestDatabase _database = null!;

    public async Task InitializeAsync() => _database = await SqliteTestDatabase.CreateAsync();

    public async Task DisposeAsync() => await _database.DisposeAsync();

    [Fact]
    public async Task Add_and_save_sets_audit_fields_and_publishes_domain_event()
    {
        var product = Product.Create("Desk", null, "DSK-1", 10m, 1);

        await using (var context = _database.CreateContext())
        {
            await new Repository<Product>(context).AddAsync(product);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using (var context = _database.CreateContext())
        {
            var saved = await new Repository<Product>(context).GetByIdAsync(product.Id);

            saved.Should().NotBeNull();
            saved!.CreatedBy.Should().Be("test-user");
            saved.CreatedAt.Should().Be(_database.Clock.Now.UtcDateTime);
            saved.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
            saved.ModifiedAt.Should().BeNull();
        }

        _database.Publisher.Verify(
            p => p.Publish(
                It.Is<INotification>(n => n is DomainEventNotification<ProductCreatedEvent>),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_sets_modified_fields_without_touching_created_fields()
    {
        var product = Product.Create("Desk", null, "DSK-2", 10m, 1);
        await using (var context = _database.CreateContext())
        {
            await new Repository<Product>(context).AddAsync(product);
            await context.SaveChangesAsync();
        }

        var createdAt = _database.Clock.Now.UtcDateTime;
        _database.Clock.Now = _database.Clock.Now.AddHours(1);
        _database.CurrentUser.SetupGet(u => u.UserId).Returns("editor");

        await using (var context = _database.CreateContext())
        {
            var loaded = await new Repository<Product>(context).GetByIdAsync(product.Id);
            loaded!.Update("Desk XL", null, 12m, 2, loaded.Status);
            await context.SaveChangesAsync();
        }

        await using (var context = _database.CreateContext())
        {
            var saved = await context.Products.SingleAsync(p => p.Id == product.Id);
            saved.CreatedAt.Should().Be(createdAt);
            saved.CreatedBy.Should().Be("test-user");
            saved.ModifiedAt.Should().Be(_database.Clock.Now.UtcDateTime);
            saved.ModifiedBy.Should().Be("editor");
        }
    }

    [Fact]
    public async Task Remove_soft_deletes_and_query_filter_hides_the_row()
    {
        var product = Product.Create("Desk", null, "DSK-3", 10m, 1);
        await using (var context = _database.CreateContext())
        {
            await new Repository<Product>(context).AddAsync(product);
            await context.SaveChangesAsync();
        }

        await using (var context = _database.CreateContext())
        {
            var repository = new Repository<Product>(context);
            repository.Remove((await repository.GetByIdAsync(product.Id))!);
            await context.SaveChangesAsync();
        }

        await using (var context = _database.CreateContext())
        {
            var repository = new Repository<Product>(context);
            (await repository.GetByIdAsync(product.Id)).Should().BeNull();
            (await repository.ExistsAsync(p => p.Sku == "DSK-3")).Should().BeFalse();

            var row = await context.Products.IgnoreQueryFilters().SingleAsync(p => p.Id == product.Id);
            row.IsDeleted.Should().BeTrue();
            row.DeletedBy.Should().Be("test-user");
            row.DeletedAt.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task ExecuteInTransactionAsync_rolls_back_all_saves_when_the_operation_fails()
    {
        await using (var context = _database.CreateContext())
        {
            var repository = new Repository<Product>(context);
            var unitOfWork = new UnitOfWork(context);

            var act = () => unitOfWork.ExecuteInTransactionAsync<int>(async ct =>
            {
                await repository.AddAsync(Product.Create("A", null, "TX-1", 1m, 1), ct);
                await unitOfWork.SaveChangesAsync(ct);
                throw new InvalidOperationException("boom");
            });

            await act.Should().ThrowAsync<InvalidOperationException>();
        }

        await using (var context = _database.CreateContext())
        {
            (await context.Products.AnyAsync(p => p.Sku == "TX-1")).Should().BeFalse();
        }
    }
}
