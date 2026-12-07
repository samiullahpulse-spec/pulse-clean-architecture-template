using MediatR;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Security;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IIdentityService identityService,
    IOptions<RegistrationOptions> registrationOptions)
    : IRequestHandler<RegisterCommand, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Use the configured spelling ("qc" -> "QC"); the validator has already rejected unknown types.
        var userType = registrationOptions.Value.FindUserType(request.UserType);

        var (result, userId) = await identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.FullName,
            userType,
            cancellationToken);

        if (!result.Succeeded || userId is null)
        {
            // Throwing inside the transaction also rolls back a partially created user.
            throw new ValidationException("Registration", result.Errors);
        }

        return new RegisterResponse(userId);
    }
}
