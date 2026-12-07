using Microsoft.Extensions.Options;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;
using MyProject.Application.Features.Users.Commands.AssignProject;

namespace MyProject.UnitTests.Features.Users;

public sealed class ProjectCommandTests
{
    private static readonly IOptions<ProjectAccessOptions> Projects =
        Options.Create(new ProjectAccessOptions { Projects = ["RodMain", "QC", "LDA"] });

    [Theory]
    [InlineData("QC", true)]
    [InlineData("qc", true)]
    [InlineData("Unknown", false)]
    [InlineData("", false)]
    public void Only_configured_projects_can_be_assigned(string project, bool expectedValid)
    {
        var result = new AssignProjectCommandValidator(Projects).Validate(new AssignProjectCommand("user-1", project));

        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public async Task Assigning_stores_the_configured_spelling()
    {
        var identity = new Mock<IIdentityService>();
        identity.Setup(i => i.UserExistsAsync("user-1", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        identity.Setup(i => i.AddToProjectAsync("user-1", "QC", It.IsAny<CancellationToken>())).ReturnsAsync(Result.Success());

        await new AssignProjectCommandHandler(identity.Object, Projects)
            .Handle(new AssignProjectCommand("user-1", "qc"), CancellationToken.None);

        identity.VerifyAll();
    }

    [Fact]
    public async Task Assigning_to_a_missing_user_throws_NotFound()
    {
        var identity = new Mock<IIdentityService>();
        identity.Setup(i => i.UserExistsAsync("ghost", It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var act = () => new AssignProjectCommandHandler(identity.Object, Projects)
            .Handle(new AssignProjectCommand("ghost", "QC"), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
