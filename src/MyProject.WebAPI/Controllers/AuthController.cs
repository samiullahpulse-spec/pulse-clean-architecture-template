using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.Features.Auth.Commands.Login;
using MyProject.Application.Features.Auth.Commands.Register;

namespace MyProject.WebAPI.Controllers;

/// <summary>Registration, token issuance and the current user.</summary>
[ApiVersion("1.0")]
[Authorize]
public sealed class AuthController(ISender sender) : ApiControllerBase
{
    /// <summary>Registers a new user in the "User" role.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<RegisterResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<RegisterResponse>.Ok(result, "User registered."));
    }

    /// <summary>Exchanges email and password for a JWT access token.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return Ok(ApiResponse<AuthResponse>.Ok(result));
    }

    /// <summary>User types a person can choose when registering (empty when user types are not used).</summary>
    [HttpGet("user-types")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<IReadOnlyList<string>>>(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<IReadOnlyList<string>>> UserTypes(
        [FromServices] IOptions<RegistrationOptions> registrationOptions) =>
        Ok(ApiResponse<IReadOnlyList<string>>.Ok(registrationOptions.Value.UserTypes));

    /// <summary>Returns the user the bearer token belongs to (a quick way to check a token works).</summary>
    [HttpGet("me")]
    [ProducesResponseType<ApiResponse<CurrentUserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public ActionResult<ApiResponse<CurrentUserResponse>> Me([FromServices] ICurrentUserService currentUser)
    {
        var roles = User.Identities
            .SelectMany(identity => identity.FindAll(identity.RoleClaimType))
            .Select(claim => claim.Value)
            .Distinct()
            .ToList();

        var response = new CurrentUserResponse(currentUser.UserId ?? string.Empty, currentUser.UserName, roles);
        return Ok(ApiResponse<CurrentUserResponse>.Ok(response));
    }
}
