namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public interface IIntegrationEventHandler<in TEvent> where TEvent : IIntegrationEvent
{
    Task Handle(TEvent integrationEvent, CancellationToken cancellationToken);
}
