using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS.Events;

public abstract class BaseIntegrationEventHandler<TEvent> : IIntegrationEventHandler<TEvent>
    where TEvent : IIntegrationEvent
{
    protected readonly ILogger Logger;

    protected BaseIntegrationEventHandler(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    public Task Handle(TEvent integrationEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        return HandlerExecution.ExecuteEventAsync(
            Logger, "IntegrationEvent", typeof(TEvent).Name, integrationEvent.EventId,
            () => HandleAsync(integrationEvent, cancellationToken), cancellationToken);
    }

    protected abstract Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
