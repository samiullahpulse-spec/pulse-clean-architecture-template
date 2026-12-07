namespace MyProject.Web.Services;

// Mirrors of the API contracts. Kept separate from the server projects so the browser
// download stays small; update them when the API contracts change.

/// <summary>The API's standard response envelope.</summary>
public sealed class ApiEnvelope<T>
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public T? Data { get; init; }

    public Dictionary<string, string[]>? Errors { get; init; }
}

public sealed record AuthResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc);

public sealed record RegisterResponse(string UserId);

public sealed record CurrentUser(string UserId, string? UserName, IReadOnlyList<string> Roles, IReadOnlyList<string> Projects);

public sealed record RegisterRequest(string Email, string Password, string? FullName);

public sealed record UserSummary(string Id, string Email, string? FullName, IReadOnlyList<string> Roles, IReadOnlyList<string> Projects);

/// <summary>Result of an API call: the data, or a message to show the user.</summary>
public sealed record ApiResult<T>(bool Succeeded, T? Data, string? Error)
{
    public static ApiResult<T> Ok(T data) => new(true, data, null);

    public static ApiResult<T> Fail(string error) => new(false, default, error);
}
