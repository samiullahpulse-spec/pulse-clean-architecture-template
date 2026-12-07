namespace MyProject.Application.Common.Models;

/// <summary>
/// Standard envelope for every API response body (success and error), so clients
/// can rely on one shape: <c>{ success, message, data, errors, traceId }</c>.
/// </summary>
public class ApiResponse
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    /// <summary>Field-level validation errors, keyed by property name.</summary>
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

    /// <summary>Correlates the response with server logs.</summary>
    public string? TraceId { get; init; }

    public static ApiResponse Ok(string? message = null) => new() { Success = true, Message = message };

    public static ApiResponse Fail(
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null,
        string? traceId = null) =>
        new() { Success = false, Message = message, Errors = errors, TraceId = traceId };
}

/// <summary>Standard envelope carrying a payload.</summary>
public sealed class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };
}
