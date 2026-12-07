using MyProject.Application.Common.Models;
using MyProject.Application.DTOs.Users;

namespace MyProject.Application.Common.Interfaces;

/// <summary>
/// User-store operations. The Application layer stays unaware of ASP.NET Core Identity,
/// so the store can be replaced (Entra ID, Keycloak, ...) by swapping the implementation.
/// </summary>
public interface IIdentityService
{
    Task<(Result Result, string? UserId)> CreateUserAsync(
        string email,
        string password,
        string? fullName,
        CancellationToken cancellationToken = default);

    /// <summary>Returns the user when the credentials are valid and the account is not locked out; otherwise null.</summary>
    Task<AuthenticatedUser?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);

    /// <summary>Users whose email or name contains <paramref name="search"/> (all users when empty), ordered by email.</summary>
    Task<IReadOnlyList<UserDto>> GetUsersAsync(string? search, int take, CancellationToken cancellationToken = default);

    Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Gives the user access to <paramref name="project"/>. Does nothing if they already have it.</summary>
    Task<Result> AddToProjectAsync(string userId, string project, CancellationToken cancellationToken = default);

    /// <summary>Removes the user's access to <paramref name="project"/>. Does nothing if they do not have it.</summary>
    Task<Result> RemoveFromProjectAsync(string userId, string project, CancellationToken cancellationToken = default);
}
