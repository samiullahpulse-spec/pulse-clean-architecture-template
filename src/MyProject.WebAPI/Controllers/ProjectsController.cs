using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;

namespace MyProject.WebAPI.Controllers;

/// <summary>
/// Projects users can be given access to (ProjectAccess:Projects). Protect your own endpoints with
/// <c>[Authorize(Policy = "Project:QC")]</c>; administrators pass every project policy.
/// </summary>
[ApiVersion("1.0")]
[Authorize]
public sealed class ProjectsController(IOptions<ProjectAccessOptions> projectOptions) : ApiControllerBase
{
    /// <summary>All configured projects.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<string>>>(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<IReadOnlyList<string>>> GetProjects() =>
        Ok(ApiResponse<IReadOnlyList<string>>.Ok(projectOptions.Value.Projects));

    /// <summary>
    /// 200 when the caller has access to the project, 403 when not. Shows how project policies work and
    /// lets a client check access before showing project features.
    /// </summary>
    [HttpGet("{project}/access")]
    [ProducesResponseType<ApiResponse<string>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<string>>> CheckAccess(
        string project,
        [FromServices] IAuthorizationService authorization)
    {
        var name = projectOptions.Value.Find(project) ?? throw new NotFoundException("Project", project);

        var result = await authorization.AuthorizeAsync(User, ProjectAccess.PolicyFor(name));
        if (!result.Succeeded)
        {
            throw new ForbiddenAccessException($"You do not have access to project '{name}'.");
        }

        return Ok(ApiResponse<string>.Ok(name, $"You have access to project '{name}'."));
    }
}
