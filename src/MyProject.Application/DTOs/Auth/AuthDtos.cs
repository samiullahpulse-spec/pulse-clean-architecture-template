namespace MyProject.Application.DTOs.Auth;

/// <summary>Returned by a successful login.</summary>
public sealed record AuthResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc);

/// <summary>Returned by a successful registration.</summary>
public sealed record RegisterResponse(string UserId);
