using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.Features.Auth.Commands.Login;
using MyProject.Application.Features.Auth.Commands.Register;
using MyProject.IntegrationTests.Infrastructure;

namespace MyProject.IntegrationTests.Api;

/// <summary>API configured with user types, as created by <c>dotnet new pulse-api --user-types "QC,LDA"</c>.</summary>
public sealed class UserTypesWebApplicationFactory : CustomWebApplicationFactory
{
    protected override string[] UserTypes => ["QC", "LDA"];
}

public sealed class UserTypeRegistrationTests(UserTypesWebApplicationFactory factory)
    : IClassFixture<UserTypesWebApplicationFactory>
{
    private const string ValidPassword = "Str0ng!Passw0rd";

    [Fact]
    public async Task User_types_are_listed_for_the_registration_form()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/auth/user-types");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.ReadApiResponseAsync<string[]>()).Data.Should().Equal("QC", "LDA");
    }

    [Fact]
    public async Task Registering_with_a_user_type_grants_that_role()
    {
        var client = factory.CreateClient();
        var email = $"qc-{Guid.NewGuid():N}@example.test";

        (await client.PostAsJsonAsync("/api/v1/auth/register", new RegisterCommand(email, ValidPassword, "QC Person", "qc")))
            .StatusCode.Should().Be(HttpStatusCode.Created);

        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginCommand(email, ValidPassword));
        var token = (await login.ReadApiResponseAsync<AuthResponse>()).Data!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var me = (await (await client.GetAsync("/api/v1/auth/me")).ReadApiResponseAsync<CurrentUserResponse>()).Data!;
        me.Roles.Should().BeEquivalentTo("User", "QC");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Administrator")]
    [InlineData("Unknown")]
    public async Task Registering_without_a_valid_user_type_returns_400(string? userType)
    {
        var email = $"x-{Guid.NewGuid():N}@example.test";

        var response = await factory.CreateClient().PostAsJsonAsync(
            "/api/v1/auth/register",
            new RegisterCommand(email, ValidPassword, null, userType));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
