using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Core = Kasbi.Foundation.CleanArchitecture.Application.CQRS.Events;
using global::MediatR;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Events;

public abstract class BaseDomainEventHandler<TEvent>(ILogger logger)
    : Core.BaseEventHandler<TEvent>(logger), INotificationHandler<DomainEventNotification<TEvent>>
    where TEvent : IDomainEvent
{
    Task INotificationHandler<DomainEventNotification<TEvent>>.Handle(
        DomainEventNotification<TEvent> notification, CancellationToken cancellationToken)
        => Handle(notification.DomainEvent, cancellationToken);
}
