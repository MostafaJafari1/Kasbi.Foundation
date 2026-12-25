using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS.Events;

public abstract class BaseEventHandler<TEvent> : IEventHandler<TEvent>
    where TEvent : IDomainEvent
{
    protected readonly ILogger Logger;

    protected BaseEventHandler(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    public Task Handle(TEvent domainEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        return HandlerExecution.ExecuteEventAsync(
            Logger, "DomainEvent", typeof(TEvent).Name, domainEvent.EventId,
            () => HandleAsync(domainEvent, cancellationToken), cancellationToken);
    }

    protected abstract Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken);
}
