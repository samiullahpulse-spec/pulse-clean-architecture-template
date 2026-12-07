using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.Features.Auth.Commands.Login;
using MyProject.Application.Features.Auth.Commands.Register;

namespace MyProject.WebAPI.Controllers;

/// <summary>Registration and token issuance.</summary>
[ApiVersion("1.0")]
[AllowAnonymous]
public sealed class AuthController(ISender sender) : ApiControllerBase
{
    /// <summary>Registers a new user in the "User" role.</summary>
    [HttpPost("register")]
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
    [ProducesResponseType<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return Ok(ApiResponse<AuthResponse>.Ok(result));
    }
}
