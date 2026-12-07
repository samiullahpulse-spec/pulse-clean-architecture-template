using FluentValidation;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Security;

namespace MyProject.Application.Features.Users.Commands.AssignProject;

public sealed class AssignProjectCommandValidator : AbstractValidator<AssignProjectCommand>
{
    public AssignProjectCommandValidator(IOptions<ProjectAccessOptions> projectOptions)
    {
        var options = projectOptions.Value;

        RuleFor(c => c.UserId).NotEmpty();

        RuleFor(c => c.Project)
            .NotEmpty()
            .Must(project => options.Find(project) is not null)
            .WithMessage(options.Projects.Length == 0
                ? "No projects are configured (ProjectAccess:Projects)."
                : $"Project must be one of: {string.Join(", ", options.Projects)}.");
    }
}
