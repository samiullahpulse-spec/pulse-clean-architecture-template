namespace MyProject.Application.Common.Exceptions;

/// <summary>Caller could not be authenticated (e.g. bad credentials). Mapped to HTTP 401.</summary>
public sealed class UnauthorizedException(string message = "Authentication failed.") : Exception(message);
