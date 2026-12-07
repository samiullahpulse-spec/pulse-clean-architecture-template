using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.Features.Auth.Commands.Login;
using MyProject.Application.Features.Auth.Commands.Register;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Api;

[Collection(ApiTestCollection.Name)]
public sealed class AuthAndHealthEndpointsTests(CustomWebApplicationFactory factory)
{
    // Test-only password that satisfies the default Identity policy.
    private const string ValidPassword = "Str0ng!Passw0rd";

    [Fact]
    public async Task Register_then_login_issues_a_jwt_that_authorizes_requests()
    {
        var client = factory.CreateAnonymousClient();
        var email = $"user-{Guid.NewGuid():N}@example.test";

        var register = await client.PostAsJsonAsync("/api/v1/auth/register", new RegisterCommand(email, ValidPassword, "Test User"));
        register.StatusCode.Should().Be(HttpStatusCode.Created);
        var userId = (await register.ReadApiResponseAsync<RegisterResponse>()).Data!.UserId;

        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginCommand(email, ValidPassword));
        login.StatusCode.Should().Be(HttpStatusCode.OK);
        var token = (await login.ReadApiResponseAsync<AuthResponse>()).Data!;
        token.TokenType.Should().Be("Bearer");
        token.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow);

        // The real JWT bearer handler validates the token (no test headers on this client).
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        var me = await client.GetAsync("/api/v1/auth/me");

        me.StatusCode.Should().Be(HttpStatusCode.OK);
        var currentUser = (await me.ReadApiResponseAsync<CurrentUserResponse>()).Data!;
        currentUser.UserId.Should().Be(userId);
        currentUser.UserName.Should().Be(email);
        currentUser.Roles.Should().Contain("User");
    }

    [Fact]
    public async Task Me_returns_the_callers_id_and_roles()
    {
        var response = await factory.CreateAdminClient().GetAsync("/api/v1/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var currentUser = (await response.ReadApiResponseAsync<CurrentUserResponse>()).Data!;
        currentUser.UserId.Should().NotBeNullOrWhiteSpace();
        currentUser.Roles.Should().BeEquivalentTo("Administrator", "User");
    }

    [Fact]
    public async Task Me_without_a_token_returns_401()
    {
        var response = await factory.CreateAnonymousClient().GetAsync("/api/v1/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        var client = factory.CreateAnonymousClient();
        var email = $"user-{Guid.NewGuid():N}@example.test";
        (await client.PostAsJsonAsync("/api/v1/auth/register", new RegisterCommand(email, ValidPassword, null)))
            .EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginCommand(email, "Wrong!Passw0rd"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_with_weak_password_returns_400_and_creates_nothing()
    {
        var client = factory.CreateAnonymousClient();
        var email = $"user-{Guid.NewGuid():N}@example.test";

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", new RegisterCommand(email, "alllowercase", null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.ReadApiResponseAsync()).Errors.Should().ContainKey("Registration");

        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginCommand(email, "alllowercase"));
        login.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task A_tampered_token_is_rejected()
    {
        var client = factory.CreateAnonymousClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiJ9.e30.invalid");

        var response = await client.GetAsync("/api/v1/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Health_endpoints_report_healthy(string path)
    {
        var response = await factory.CreateAnonymousClient().GetAsync(path);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain("\"Healthy\"");
    }

    [Fact]
    public async Task Responses_echo_the_correlation_id()
    {
        var client = factory.CreateAnonymousClient();
        client.DefaultRequestHeaders.Add("X-Correlation-ID", "test-correlation-123");

        var response = await client.GetAsync("/health/live");

        response.Headers.GetValues("X-Correlation-ID").Should().ContainSingle("test-correlation-123");
    }
}
