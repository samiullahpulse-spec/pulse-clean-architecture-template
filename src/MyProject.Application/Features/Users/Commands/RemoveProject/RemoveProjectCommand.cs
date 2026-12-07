using MediatR;

namespace MyProject.Application.Features.Users.Commands.RemoveProject;

/// <summary>Removes a user's access to a project. Takes effect when their current access token expires or they sign in again.</summary>
public sealed record RemoveProjectCommand(string UserId, string Project) : IRequest;
