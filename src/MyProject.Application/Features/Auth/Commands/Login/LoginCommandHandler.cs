using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(IIdentityService identityService, ITokenService tokenService)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Same message for unknown user / wrong password / locked out: no account enumeration.
        var user = await identityService.ValidateCredentialsAsync(request.Email, request.Password, cancellationToken)
            ?? throw new UnauthorizedException("Invalid email or password.");

        var token = tokenService.CreateAccessToken(user);

        return new AuthResponse(token.Token, "Bearer", token.ExpiresAtUtc);
    }
}
