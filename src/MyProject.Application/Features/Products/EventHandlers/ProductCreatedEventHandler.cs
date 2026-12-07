using MediatR;
using Microsoft.Extensions.Logging;
using MyProject.Application.Common.Models;
using MyProject.Domain.Events;

namespace MyProject.Application.Features.Products.EventHandlers;

/// <summary>
/// Example domain-event handler. Replace the log call with real side effects
/// (cache invalidation, outbox message, notification, ...).
/// </summary>
public sealed class ProductCreatedEventHandler(ILogger<ProductCreatedEventHandler> logger)
    : INotificationHandler<DomainEventNotification<ProductCreatedEvent>>
{
    public Task Handle(DomainEventNotification<ProductCreatedEvent> notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Product {ProductId} created with SKU {Sku}",
            notification.DomainEvent.ProductId,
            notification.DomainEvent.Sku);

        return Task.CompletedTask;
    }
}
