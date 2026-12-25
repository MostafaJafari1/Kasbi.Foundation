namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public interface IIntegrationEvent
{
    Guid EventId { get; }

    DateTimeOffset OccurredAt { get; }
}
