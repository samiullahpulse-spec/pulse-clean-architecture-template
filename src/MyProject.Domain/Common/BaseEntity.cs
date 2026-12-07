using System.ComponentModel.DataAnnotations.Schema;

namespace MyProject.Domain.Common;

/// <summary>
/// Base type for every entity: identity plus domain-event support.
/// </summary>
public abstract class BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Primary key. Version 7 GUIDs are time-ordered, which keeps clustered indexes healthy
    /// and lets the id be known before the entity is saved.
    /// </summary>
    public Guid Id { get; protected set; } = Guid.CreateVersion7();

    /// <summary>Events raised by this entity, dispatched when changes are saved.</summary>
    [NotMapped]
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}
