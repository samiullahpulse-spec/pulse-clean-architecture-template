using Microsoft.AspNetCore.Identity;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;

namespace MyProject.Infrastructure.Identity;

/// <summary>ASP.NET Core Identity implementation of <see cref="IIdentityService"/>.</summary>
public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IIdentityService
{
    public async Task<(Result Result, string? UserId)> CreateUserAsync(
        string email,
        string password,
        string? fullName,
        string? userType,
        CancellationToken cancellationToken = default)
    {
        List<string> roles = [Roles.User];
        if (!string.IsNullOrWhiteSpace(userType))
        {
            // User-type roles are normally seeded at startup; create on demand if seeding is off.
            if (!await roleManager.RoleExistsAsync(userType))
            {
                var roleCreated = await roleManager.CreateAsync(new IdentityRole(userType));
                if (!roleCreated.Succeeded)
                {
                    return (roleCreated.ToApplicationResult(), null);
                }
            }

            roles.Add(userType);
        }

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

        var roleAssigned = await userManager.AddToRolesAsync(user, roles);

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
