using MediatR;
using MyProject.Domain.Common;

namespace MyProject.Application.Common.Models;

/// <summary>
/// Adapts a library-free <see cref="IDomainEvent"/> to a MediatR notification.
/// Handle a domain event with
/// <c>INotificationHandler&lt;DomainEventNotification&lt;TEvent&gt;&gt;</c>.
/// </summary>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
