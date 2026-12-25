using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public interface IEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
