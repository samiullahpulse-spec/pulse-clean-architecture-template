namespace MyProject.Domain.Common;

/// <summary>
/// Thrown when a business rule (invariant) of the domain model is violated.
/// Mapped to HTTP 422 by the API.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
