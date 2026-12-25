namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class, IIntegrationEvent;
}
