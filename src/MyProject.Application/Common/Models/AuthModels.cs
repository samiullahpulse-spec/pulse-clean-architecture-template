namespace MyProject.Application.Common.Models;

/// <summary>A user whose credentials have been verified.</summary>
public sealed record AuthenticatedUser(
    string Id,
    string Email,
    string UserName,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Projects);

/// <summary>An issued access token.</summary>
public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);
