using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;
using MyProject.Application.DTOs.Users;

namespace MyProject.Infrastructure.Identity;

/// <summary>
/// ASP.NET Core Identity implementation of <see cref="IIdentityService"/>.
/// Project membership is stored as Identity user claims of type <see cref="ProjectAccess.ClaimType"/>
/// (table AspNetUserClaims), so no extra tables or migrations are needed.
/// </summary>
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
        var projects = await GetProjectsAsync(user);

        return new AuthenticatedUser(user.Id, user.Email!, user.UserName!, roles.ToArray(), projects);
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(string? search, int take, CancellationToken cancellationToken = default)
    {
        var query = userManager.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(u => u.Email!.Contains(term) || (u.FullName != null && u.FullName.Contains(term)));
        }

        var users = await query.OrderBy(u => u.Email).Take(take).ToListAsync(cancellationToken);

        // Per-user lookups are fine for an admin page capped at "take" rows.
        var result = new List<UserDto>(users.Count);
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserDto(user.Id, user.Email!, user.FullName, roles.Order().ToArray(), await GetProjectsAsync(user)));
        }

        return result;
    }

    public async Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default) =>
        await userManager.FindByIdAsync(userId) is not null;

    public async Task<Result> AddToProjectAsync(string userId, string project, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure([$"User '{userId}' was not found."]);
        }

        var claims = await userManager.GetClaimsAsync(user);
        if (claims.Any(c => c.Type == ProjectAccess.ClaimType && c.Value == project))
        {
            return Result.Success();
        }

        return (await userManager.AddClaimAsync(user, new Claim(ProjectAccess.ClaimType, project))).ToApplicationResult();
    }

    public async Task<Result> RemoveFromProjectAsync(string userId, string project, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure([$"User '{userId}' was not found."]);
        }

        var matches = (await userManager.GetClaimsAsync(user))
            .Where(c => c.Type == ProjectAccess.ClaimType && string.Equals(c.Value, project, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count == 0
            ? Result.Success()
            : (await userManager.RemoveClaimsAsync(user, matches)).ToApplicationResult();
    }

    private async Task<string[]> GetProjectsAsync(ApplicationUser user) =>
        (await userManager.GetClaimsAsync(user))
            .Where(c => c.Type == ProjectAccess.ClaimType)
            .Select(c => c.Value)
            .Order()
            .ToArray();
}

internal static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result) =>
        result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
}
