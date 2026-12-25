using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Events;

public static class DomainEventPublisherExtensions
{
    public static Task PublishDomainEventAsync(
        this IPublisher publisher, IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(publisher);
        ArgumentNullException.ThrowIfNull(domainEvent);
        cancellationToken.ThrowIfCancellationRequested();

        var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
        var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;

        return publisher.Publish(notification, cancellationToken);
    }
}
