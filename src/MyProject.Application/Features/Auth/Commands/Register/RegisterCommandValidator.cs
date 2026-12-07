using FluentValidation;

namespace MyProject.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(256);

        // Complexity rules are enforced by the identity provider; this is a fast first check.
        RuleFor(c => c.Password).NotEmpty().MinimumLength(8).MaximumLength(128);

        RuleFor(c => c.FullName).MaximumLength(100);
    }
}
