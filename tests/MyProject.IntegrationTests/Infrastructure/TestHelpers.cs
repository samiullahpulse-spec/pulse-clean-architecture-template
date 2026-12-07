using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;

namespace MyProject.IntegrationTests.Infrastructure;

/// <summary>Shares one API instance (and database) across all API test classes.</summary>
[CollectionDefinition(Name)]
public sealed class ApiTestCollection : ICollectionFixture<CustomWebApplicationFactory>
{
    public const string Name = "Api";
}

public static class TestHelpers
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static HttpClient CreateAnonymousClient(this CustomWebApplicationFactory factory) => factory.CreateClient();

    public static HttpClient CreateUserClient(this CustomWebApplicationFactory factory, string? userId = null) =>
        factory.CreateClientAs(userId ?? Guid.NewGuid().ToString(), Roles.User);

    public static HttpClient CreateAdminClient(this CustomWebApplicationFactory factory) =>
        factory.CreateClientAs(Guid.NewGuid().ToString(), Roles.Administrator, Roles.User);

    public static HttpClient CreateClientAs(this CustomWebApplicationFactory factory, string userId, params string[] roles)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, userId);
        client.DefaultRequestHeaders.Add(TestAuthHandler.RolesHeader, string.Join(',', roles));
        return client;
    }

    public static async Task<ApiResponse<T>> ReadApiResponseAsync<T>(this HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ApiResponse<T>>(Json))!;

    public static async Task<ApiResponse> ReadApiResponseAsync(this HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ApiResponse>(Json))!;

#if (IncludeSample)
    /// <summary>Unique SKU so tests sharing one database never collide.</summary>
    public static string UniqueSku(string prefix = "SKU") => $"{prefix}-{Guid.NewGuid():N}"[..20].ToUpperInvariant();
#endif
}
