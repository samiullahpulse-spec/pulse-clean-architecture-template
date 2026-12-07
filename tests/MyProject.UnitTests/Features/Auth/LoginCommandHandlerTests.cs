using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Features.Auth.Commands.Login;

namespace MyProject.UnitTests.Features.Auth;

public sealed class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<ITokenService> _tokens = new();

    [Fact]
    public async Task Valid_credentials_return_bearer_token()
    {
        var user = new AuthenticatedUser("u1", "a@b.test", "a@b.test", ["User"], ["QC"]);
        var expires = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        _identity.Setup(i => i.ValidateCredentialsAsync("a@b.test", "pw", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _tokens.Setup(t => t.CreateAccessToken(user)).Returns(new AccessToken("jwt", expires));

        var result = await new LoginCommandHandler(_identity.Object, _tokens.Object)
            .Handle(new LoginCommand("a@b.test", "pw"), CancellationToken.None);

        result.AccessToken.Should().Be("jwt");
        result.TokenType.Should().Be("Bearer");
        result.ExpiresAtUtc.Should().Be(expires);
    }

    [Fact]
    public async Task Invalid_credentials_throw_UnauthorizedException()
    {
        var act = () => new LoginCommandHandler(_identity.Object, _tokens.Object)
            .Handle(new LoginCommand("a@b.test", "wrong"), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
        _tokens.Verify(t => t.CreateAccessToken(It.IsAny<AuthenticatedUser>()), Times.Never);
    }
}
