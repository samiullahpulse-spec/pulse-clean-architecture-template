using FluentValidation;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Security;

namespace MyProject.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(IOptions<RegistrationOptions> registrationOptions)
    {
        var registration = registrationOptions.Value;

        RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(256);

        // Complexity rules are enforced by the identity provider; this is a fast first check.
        RuleFor(c => c.Password).NotEmpty().MinimumLength(8).MaximumLength(128);

        RuleFor(c => c.FullName).MaximumLength(100);

        if (registration.UserTypes.Length > 0)
        {
            RuleFor(c => c.UserType)
                .NotEmpty()
                .Must(type => registration.FindUserType(type) is not null)
                .WithMessage($"User type must be one of: {string.Join(", ", registration.UserTypes)}.");
        }
        else
        {
            RuleFor(c => c.UserType)
                .Empty()
                .WithMessage("User types are not enabled for registration.");
        }
    }
}
