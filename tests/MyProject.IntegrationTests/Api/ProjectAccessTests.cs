using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.DTOs.Users;
using MyProject.Application.Features.Auth.Commands.Login;
using MyProject.Application.Features.Auth.Commands.Register;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Api;

/// <summary>Projects QC and LDA are configured by <see cref="CustomWebApplicationFactory"/>.</summary>
[Collection(ApiTestCollection.Name)]
public sealed class ProjectAccessTests(CustomWebApplicationFactory factory)
{
    private const string ValidPassword = "Str0ng!Passw0rd";

    [Fact]
    public async Task Signed_in_users_can_list_the_projects()
    {
        var response = await factory.CreateUserClient().GetAsync("/api/v1/projects");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.ReadApiResponseAsync<string[]>()).Data.Should().Equal("QC", "LDA");
    }

    [Fact]
    public async Task Admin_assigns_a_project_and_the_user_gets_access_to_it_only()
    {
        var (email, userId) = await RegisterAsync();
        var admin = factory.CreateAdminClient();

        (await admin.PutAsync($"/api/v1/users/{userId}/projects/qc", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        var users = (await (await admin.GetAsync($"/api/v1/users?search={email}")).ReadApiResponseAsync<UserDto[]>()).Data!;
        users.Should().ContainSingle().Which.Projects.Should().Equal("QC");

        var client = await SignInAsync(email);
        var me = (await (await client.GetAsync("/api/v1/auth/me")).ReadApiResponseAsync<CurrentUserResponse>()).Data!;
        me.Projects.Should().Equal("QC");

        (await client.GetAsync("/api/v1/projects/QC/access")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/api/v1/projects/LDA/access")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await client.GetAsync("/api/v1/projects/Unknown/access")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Removing_a_project_takes_effect_at_the_next_sign_in()
    {
        var (email, userId) = await RegisterAsync();
        var admin = factory.CreateAdminClient();
        await admin.PutAsync($"/api/v1/users/{userId}/projects/LDA", null);

        (await admin.DeleteAsync($"/api/v1/users/{userId}/projects/LDA")).StatusCode.Should().Be(HttpStatusCode.OK);

        var client = await SignInAsync(email);
        (await client.GetAsync("/api/v1/projects/LDA/access")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrators_have_access_to_every_project()
    {
        var response = await factory.CreateAdminClient().GetAsync("/api/v1/projects/LDA/access");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Only_administrators_manage_users()
    {
        var (_, userId) = await RegisterAsync();
        var user = factory.CreateUserClient();

        (await user.GetAsync("/api/v1/users")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await user.PutAsync($"/api/v1/users/{userId}/projects/QC", null)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Assigning_an_unknown_project_or_user_fails()
    {
        var (_, userId) = await RegisterAsync();
        var admin = factory.CreateAdminClient();

        (await admin.PutAsync($"/api/v1/users/{userId}/projects/Unknown", null)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/api/v1/users/no-such-user/projects/QC", null)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private async Task<(string Email, string UserId)> RegisterAsync()
    {
        var email = $"user-{Guid.NewGuid():N}@example.test";
        var response = await factory.CreateAnonymousClient()
            .PostAsJsonAsync("/api/v1/auth/register", new RegisterCommand(email, ValidPassword, null));
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (email, (await response.ReadApiResponseAsync<RegisterResponse>()).Data!.UserId);
    }

    /// <summary>Signs in through the real login endpoint, so the JWT carries the user's current projects.</summary>
    private async Task<HttpClient> SignInAsync(string email)
    {
        var client = factory.CreateAnonymousClient();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginCommand(email, ValidPassword));
        var token = (await login.ReadApiResponseAsync<AuthResponse>()).Data!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }
}
