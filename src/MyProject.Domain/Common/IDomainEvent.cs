namespace MyProject.Domain.Common;

/// <summary>
/// Marker for domain events. Kept free of any library type (e.g. MediatR)
/// so the Domain project has zero dependencies.
/// </summary>
public interface IDomainEvent;
