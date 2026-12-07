namespace MyProject.Application.Common.Exceptions;

/// <summary>Request conflicts with current state (e.g. duplicate key). Mapped to HTTP 409.</summary>
public sealed class ConflictException(string message) : Exception(message);
