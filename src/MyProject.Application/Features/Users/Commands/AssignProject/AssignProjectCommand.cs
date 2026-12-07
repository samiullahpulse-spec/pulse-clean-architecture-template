using MediatR;

namespace MyProject.Application.Features.Users.Commands.AssignProject;

/// <summary>Gives a user access to a project. The user gets it in their next access token (next sign-in).</summary>
public sealed record AssignProjectCommand(string UserId, string Project) : IRequest;
