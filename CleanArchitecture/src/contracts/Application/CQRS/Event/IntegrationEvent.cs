namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;

public abstract record IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent(Guid eventId, DateTimeOffset occurredAt)
    {
        if (eventId == Guid.Empty)
            throw new ArgumentException("Event identifier must not be empty.", nameof(eventId));

        if (occurredAt == default)
            throw new ArgumentException("Event occurrence time must be specified.", nameof(occurredAt));

        EventId = eventId;
        OccurredAt = occurredAt.ToUniversalTime();
    }

    public Guid EventId { get; }
    public DateTimeOffset OccurredAt { get; }
}
