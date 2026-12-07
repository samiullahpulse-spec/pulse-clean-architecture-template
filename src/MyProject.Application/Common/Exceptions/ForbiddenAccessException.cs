namespace MyProject.Application.Common.Exceptions;

/// <summary>Authenticated user lacks permission for the operation. Mapped to HTTP 403.</summary>
public sealed class ForbiddenAccessException(string message = "You do not have permission to perform this action.")
    : Exception(message);
