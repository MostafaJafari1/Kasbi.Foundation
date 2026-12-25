using System.Text.Json;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Event;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Contracts.Tests.Events;

public sealed class IntegrationEventTests
{
    [Fact]
    public void Event_metadata_survives_serialization()
    {
        var id = Guid.NewGuid();
        var occurredAt = new DateTimeOffset(2026, 12, 25, 10, 0, 0, TimeSpan.FromHours(3));
        var original = new TripAssigned(id, occurredAt, 100);

        var json = JsonSerializer.Serialize(original);
        var restored = Assert.IsType<TripAssigned>(JsonSerializer.Deserialize<TripAssigned>(json));

        Assert.Equal(id, restored.EventId);
        Assert.Equal(occurredAt.ToUniversalTime(), restored.OccurredAt);
        Assert.Equal(TimeSpan.Zero, restored.OccurredAt.Offset);
        Assert.Equal(100L, restored.TripId);
    }

    [Fact]
    public void Invalid_event_metadata_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new TripAssigned(Guid.Empty, DateTimeOffset.UtcNow, 1));
        Assert.Throws<ArgumentException>(() => new TripAssigned(Guid.NewGuid(), default, 1));
    }

    public sealed record TripAssigned : IntegrationEvent
    {
        public TripAssigned(Guid eventId, DateTimeOffset occurredAt, long tripId)
            : base(eventId, occurredAt) => TripId = tripId;

        public long TripId { get; }
    }
}
