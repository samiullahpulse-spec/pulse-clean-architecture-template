using MyProject.Application.Features.Products.Queries.GetProducts;
using MyProject.Domain.Entities;
using MyProject.Domain.Enums;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Persistence;

/// <summary>Query handlers run against a real relational provider to verify SQL translation.</summary>
public sealed class GetProductsQueryHandlerTests : IAsyncLifetime
{
    private SqliteTestDatabase _database = null!;

    public async Task InitializeAsync()
    {
        _database = await SqliteTestDatabase.CreateAsync();

        await using var context = _database.CreateContext();
        var discontinued = Product.Create("Old Lamp", null, "LMP-1", 5m, 0);
        discontinued.Update("Old Lamp", null, 5m, 0, ProductStatus.Discontinued);

        context.Products.AddRange(
            Product.Create("Desk", null, "DSK-1", 100m, 1),
            Product.Create("Chair", null, "CHR-1", 50m, 1),
            Product.Create("Desk Lamp", null, "LMP-2", 20m, 1),
            discontinued);
        await context.SaveChangesAsync();
    }

    public async Task DisposeAsync() => await _database.DisposeAsync();

    [Fact]
    public async Task Filters_by_search_term_and_status_and_sorts_by_name()
    {
        await using var context = _database.CreateContext();
        var handler = new GetProductsQueryHandler(context);

        var result = await handler.Handle(
            new GetProductsQuery { SearchTerm = "Lamp", Status = ProductStatus.Active, SortBy = "name" },
            CancellationToken.None);

        result.Items.Select(p => p.Name).Should().Equal("Desk Lamp");
    }

    [Fact]
    public async Task Pages_results_and_reports_metadata()
    {
        await using var context = _database.CreateContext();
        var handler = new GetProductsQueryHandler(context);

        var result = await handler.Handle(
            new GetProductsQuery { PageNumber = 2, PageSize = 3, SortBy = "name" },
            CancellationToken.None);

        result.TotalCount.Should().Be(4);
        result.TotalPages.Should().Be(2);
        result.HasPreviousPage.Should().BeTrue();
        result.HasNextPage.Should().BeFalse();
        result.Items.Select(p => p.Name).Should().Equal("Old Lamp");
    }
}
