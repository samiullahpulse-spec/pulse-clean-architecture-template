using MediatR;
using MyProject.Application.DTOs.Users;

namespace MyProject.Application.Features.Users.Queries.GetUsers;

/// <summary>Users for the administration page, filtered by email or name.</summary>
public sealed record GetUsersQuery(string? Search) : IRequest<IReadOnlyList<UserDto>>
{
    public const int MaxResults = 100;
}
