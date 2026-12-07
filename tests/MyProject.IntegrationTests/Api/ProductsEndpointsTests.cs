using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Products;
using MyProject.Application.Features.Products.Commands.CreateProduct;
using MyProject.Domain.Enums;
using MyProject.Infrastructure.Persistence.Context;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Api;

[Collection(ApiTestCollection.Name)]
public sealed class ProductsEndpointsTests(CustomWebApplicationFactory factory)
{
    private const string BaseUrl = "/api/v1/products";

    [Fact]
    public async Task Create_returns_201_with_location_and_audits_the_caller()
    {
        var userId = Guid.NewGuid().ToString();
        var client = factory.CreateUserClient(userId);
        var sku = TestHelpers.UniqueSku();

        var response = await client.PostAsJsonAsync(BaseUrl, new CreateProductCommand("Desk", "Oak", sku, 199.99m, 5));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.ReadApiResponseAsync<ProductDto>();
        body.Success.Should().BeTrue();
        body.Data!.Sku.Should().Be(sku);
        body.Data.Status.Should().Be(ProductStatus.Active);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var row = await db.Products.SingleAsync(p => p.Id == body.Data.Id);
        row.CreatedBy.Should().Be(userId);
    }

    [Fact]
    public async Task Create_without_authentication_returns_401_envelope()
    {
        var response = await factory.CreateAnonymousClient()
            .PostAsJsonAsync(BaseUrl, new CreateProductCommand("Desk", null, TestHelpers.UniqueSku(), 1m, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await response.ReadApiResponseAsync()).Success.Should().BeFalse();
    }

    [Fact]
    public async Task Create_with_invalid_payload_returns_400_with_field_errors()
    {
        var response = await factory.CreateUserClient()
            .PostAsJsonAsync(BaseUrl, new CreateProductCommand("", null, "bad sku!", -1m, 1));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.ReadApiResponseAsync();
        body.Errors.Should().ContainKeys("Name", "Sku", "Price");
        body.TraceId.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Create_with_duplicate_sku_returns_409()
    {
        var client = factory.CreateUserClient();
        var sku = TestHelpers.UniqueSku();
        (await client.PostAsJsonAsync(BaseUrl, new CreateProductCommand("A", null, sku, 1m, 1))).EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync(BaseUrl, new CreateProductCommand("B", null, sku.ToLowerInvariant(), 1m, 1));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Get_by_id_returns_product_and_404_for_unknown_id()
    {
        var created = await CreateProductAsync("Lamp");
        var client = factory.CreateAnonymousClient();

        var found = await client.GetAsync($"{BaseUrl}/{created.Id}");
        var missing = await client.GetAsync($"{BaseUrl}/{Guid.NewGuid()}");

        found.StatusCode.Should().Be(HttpStatusCode.OK);
        (await found.ReadApiResponseAsync<ProductDto>()).Data!.Name.Should().Be("Lamp");
        missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_changes_product()
    {
        var created = await CreateProductAsync("Chair");

        var response = await factory.CreateUserClient().PutAsJsonAsync(
            $"{BaseUrl}/{created.Id}",
            new UpdateProductRequest("Chair Pro", "Ergonomic", 120m, 3, ProductStatus.Discontinued),
            TestHelpers.Json);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = (await response.ReadApiResponseAsync<ProductDto>()).Data!;
        updated.Name.Should().Be("Chair Pro");
        updated.Status.Should().Be(ProductStatus.Discontinued);
        updated.ModifiedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Delete_requires_administrator_role()
    {
        var created = await CreateProductAsync("Shelf");

        var response = await factory.CreateUserClient().DeleteAsync($"{BaseUrl}/{created.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await response.ReadApiResponseAsync()).Success.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_as_administrator_soft_deletes()
    {
        var created = await CreateProductAsync("Cabinet");

        var response = await factory.CreateAdminClient().DeleteAsync($"{BaseUrl}/{created.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await factory.CreateAnonymousClient().GetAsync($"{BaseUrl}/{created.Id}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var row = await db.Products.IgnoreQueryFilters().SingleAsync(p => p.Id == created.Id);
        row.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task List_supports_search_and_paging()
    {
        var marker = Guid.NewGuid().ToString("N")[..8];
        foreach (var name in new[] { "Alpha", "Bravo", "Charlie" })
        {
            await CreateProductAsync($"{marker}-{name}");
        }

        var response = await factory.CreateAnonymousClient()
            .GetAsync($"{BaseUrl}?searchTerm={marker}&pageNumber=2&pageSize=2&sortBy=name");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var page = (await response.ReadApiResponseAsync<PagedResult<ProductDto>>()).Data!;
        page.TotalCount.Should().Be(3);
        page.TotalPages.Should().Be(2);
        page.Items.Select(p => p.Name).Should().Equal($"{marker}-Charlie");
    }

    [Fact]
    public async Task List_with_unknown_sort_field_returns_400()
    {
        var response = await factory.CreateAnonymousClient().GetAsync($"{BaseUrl}?sortBy=passwordHash");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.ReadApiResponseAsync()).Errors.Should().ContainKey("SortBy");
    }

    private async Task<ProductDto> CreateProductAsync(string name)
    {
        var response = await factory.CreateUserClient()
            .PostAsJsonAsync(BaseUrl, new CreateProductCommand(name, null, TestHelpers.UniqueSku(), 10m, 1));
        response.EnsureSuccessStatusCode();
        return (await response.ReadApiResponseAsync<ProductDto>()).Data!;
    }
}
