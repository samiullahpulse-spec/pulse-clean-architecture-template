using Microsoft.AspNetCore.Identity;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;

namespace MyProject.Infrastructure.Identity;

/// <summary>ASP.NET Core Identity implementation of <see cref="IIdentityService"/>.</summary>
public sealed class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    public async Task<(Result Result, string? UserId)> CreateUserAsync(
        string email,
        string password,
        string? fullName,
        CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
        };

        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            return (created.ToApplicationResult(), null);
        }

        var roleAssigned = await userManager.AddToRoleAsync(user, Roles.User);

        return (roleAssigned.ToApplicationResult(), roleAssigned.Succeeded ? user.Id : null);
    }

    public async Task<AuthenticatedUser?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user); // counts towards lockout
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(user);
        var roles = await userManager.GetRolesAsync(user);

        return new AuthenticatedUser(user.Id, user.Email!, user.UserName!, roles.ToArray());
    }
}

internal static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result) =>
        result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
}
