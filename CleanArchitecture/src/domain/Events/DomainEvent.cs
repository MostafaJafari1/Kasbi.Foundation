using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Events;

public abstract record DomainEvent : IDomainEvent
{
    public Guid EventId { get; }

    public DateTimeOffset OccurredAt { get; }

    protected DomainEvent()
        : this(Guid.NewGuid(), DateTimeOffset.UtcNow)
    {
    }

    protected DomainEvent(
        Guid eventId,
        DateTimeOffset occurredAt)
    {
        if (eventId == Guid.Empty)
            throw new ArgumentException(
                "Event identity cannot be empty.",
                nameof(eventId));

        EventId = eventId;
        OccurredAt = occurredAt.ToUniversalTime();
    }
}