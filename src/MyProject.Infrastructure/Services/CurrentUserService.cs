using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using MyProject.Application.Common.Interfaces;

namespace MyProject.Infrastructure.Services;

/// <summary>Reads the current user from the HTTP request's claims principal.</summary>
public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string? UserId => httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

    public string? UserName => httpContextAccessor.HttpContext?.User.Identity?.Name;

    public bool IsAuthenticated => httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public bool IsInRole(string role) => httpContextAccessor.HttpContext?.User.IsInRole(role) ?? false;
}
