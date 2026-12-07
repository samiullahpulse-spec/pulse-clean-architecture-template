using MediatR;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Security;

namespace MyProject.Application.Features.Users.Commands.AssignProject;

public sealed class AssignProjectCommandHandler(
    IIdentityService identityService,
    IOptions<ProjectAccessOptions> projectOptions)
    : IRequestHandler<AssignProjectCommand>
{
    public async Task Handle(AssignProjectCommand request, CancellationToken cancellationToken)
    {
        if (!await identityService.UserExistsAsync(request.UserId, cancellationToken))
        {
            throw new NotFoundException("User", request.UserId);
        }

        // Store the configured spelling ("qc" -> "QC") so policies match exactly.
        var project = projectOptions.Value.Find(request.Project)!;
        var result = await identityService.AddToProjectAsync(request.UserId, project, cancellationToken);
        if (!result.Succeeded)
        {
            throw new ValidationException("Project", result.Errors);
        }
    }
}
