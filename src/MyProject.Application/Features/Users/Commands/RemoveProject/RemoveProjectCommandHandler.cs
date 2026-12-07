using MediatR;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Interfaces;

namespace MyProject.Application.Features.Users.Commands.RemoveProject;

public sealed class RemoveProjectCommandHandler(IIdentityService identityService)
    : IRequestHandler<RemoveProjectCommand>
{
    public async Task Handle(RemoveProjectCommand request, CancellationToken cancellationToken)
    {
        if (!await identityService.UserExistsAsync(request.UserId, cancellationToken))
        {
            throw new NotFoundException("User", request.UserId);
        }

        var result = await identityService.RemoveFromProjectAsync(request.UserId, request.Project, cancellationToken);
        if (!result.Succeeded)
        {
            throw new ValidationException("Project", result.Errors);
        }
    }
}
