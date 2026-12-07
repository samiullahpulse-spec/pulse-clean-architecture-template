using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(IIdentityService identityService)
    : IRequestHandler<RegisterCommand, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var (result, userId) = await identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.FullName,
            cancellationToken);

        if (!result.Succeeded || userId is null)
        {
            // Throwing inside the transaction also rolls back a partially created user.
            throw new ValidationException("Registration", result.Errors);
        }

        return new RegisterResponse(userId);
    }
}
