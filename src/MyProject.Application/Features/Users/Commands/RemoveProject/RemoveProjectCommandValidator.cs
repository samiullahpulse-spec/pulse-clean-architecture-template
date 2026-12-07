using FluentValidation;

namespace MyProject.Application.Features.Users.Commands.RemoveProject;

public sealed class RemoveProjectCommandValidator : AbstractValidator<RemoveProjectCommand>
{
    public RemoveProjectCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();

        // Not limited to configured projects, so access to a project removed from configuration can still be cleaned up.
        RuleFor(c => c.Project).NotEmpty().MaximumLength(100);
    }
}
