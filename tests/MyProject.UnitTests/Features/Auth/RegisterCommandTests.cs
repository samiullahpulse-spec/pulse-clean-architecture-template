using Microsoft.Extensions.Options;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;
using MyProject.Application.Features.Auth.Commands.Register;

namespace MyProject.UnitTests.Features.Auth;

public sealed class RegisterCommandTests
{
    private const string Password = "Str0ng!Passw0rd";

    private static IOptions<RegistrationOptions> UserTypes(params string[] types) =>
        Options.Create(new RegistrationOptions { UserTypes = types });

    [Fact]
    public void Without_user_types_a_user_type_is_rejected()
    {
        var validator = new RegisterCommandValidator(UserTypes());

        validator.Validate(new RegisterCommand("a@b.test", Password, null)).IsValid.Should().BeTrue();
        validator.Validate(new RegisterCommand("a@b.test", Password, null, "QC")).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("QC", true)]
    [InlineData("qc", true)]
    [InlineData("Unknown", false)]
    [InlineData(null, false)]
    [InlineData("Administrator", false)]
    public void With_user_types_one_of_them_is_required(string? userType, bool expectedValid)
    {
        var validator = new RegisterCommandValidator(UserTypes("RodMain", "QC", "LDA"));

        var result = validator.Validate(new RegisterCommand("a@b.test", Password, null, userType));

        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public async Task Handler_passes_the_configured_spelling_of_the_user_type()
    {
        var identity = new Mock<IIdentityService>();
        identity
            .Setup(i => i.CreateUserAsync("a@b.test", Password, null, "QC", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Result.Success(), "user-1"));

        var response = await new RegisterCommandHandler(identity.Object, UserTypes("RodMain", "QC", "LDA"))
            .Handle(new RegisterCommand("a@b.test", Password, null, "qc"), CancellationToken.None);

        response.UserId.Should().Be("user-1");
        identity.VerifyAll();
    }
}
