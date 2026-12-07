using MyProject.Domain.Common;

namespace MyProject.Domain.Events;

/// <summary>Raised when a new product is created.</summary>
public sealed record ProductCreatedEvent(Guid ProductId, string Sku) : IDomainEvent;
