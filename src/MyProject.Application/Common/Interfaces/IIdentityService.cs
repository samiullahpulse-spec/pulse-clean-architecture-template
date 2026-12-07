using MyProject.Application.Common.Models;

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
}
