using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Users;
using MyProject.Application.Features.Users.Commands.AssignProject;
using MyProject.Application.Features.Users.Commands.RemoveProject;
using MyProject.Application.Features.Users.Queries.GetUsers;
using MyProject.WebAPI.Configurations;

namespace MyProject.WebAPI.Controllers;

/// <summary>User administration: find users and manage their project access. Administrators only.</summary>
[ApiVersion("1.0")]
[Authorize(Policy = AuthorizationPolicies.AdministratorOnly)]
public sealed class UsersController(ISender sender) : ApiControllerBase
{
    /// <summary>Users whose email or name contains <paramref name="search"/> (first 100, by email).</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserDto>>>> GetUsers(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var users = await sender.Send(new GetUsersQuery(search), cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<UserDto>>.Ok(users));
    }

    /// <summary>Gives the user access to the project (from their next sign-in).</summary>
    [HttpPut("{userId}/projects/{project}")]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> AssignProject(string userId, string project, CancellationToken cancellationToken)
    {
        await sender.Send(new AssignProjectCommand(userId, project), cancellationToken);
        return Ok(ApiResponse.Ok("Project access granted. The user gets it at their next sign-in."));
    }

    /// <summary>Removes the user's access to the project (once their current token expires or they sign in again).</summary>
    [HttpDelete("{userId}/projects/{project}")]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse>> RemoveProject(string userId, string project, CancellationToken cancellationToken)
    {
        await sender.Send(new RemoveProjectCommand(userId, project), cancellationToken);
        return Ok(ApiResponse.Ok("Project access removed."));
    }
}
