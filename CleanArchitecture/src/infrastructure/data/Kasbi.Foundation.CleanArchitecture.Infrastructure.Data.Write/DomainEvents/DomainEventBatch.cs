using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Write;

public sealed class DomainEventBatch
{
    private readonly (IAggregateRoot Aggregate, IDomainEvent[] Events)[] _snapshots;
    private bool _acknowledged;

    public DomainEventBatch(IEnumerable<IAggregateRoot> aggregates)
    {
        ArgumentNullException.ThrowIfNull(aggregates);
        _snapshots = aggregates.Distinct<IAggregateRoot>(ReferenceEqualityComparer.Instance)
            .Select(aggregate => (Aggregate: aggregate, Events: aggregate.DomainEvents.ToArray()))
            .Where(snapshot => snapshot.Events.Length != 0)
            .ToArray();
        Events = Array.AsReadOnly(_snapshots.SelectMany(snapshot => snapshot.Events).ToArray());
    }

    public IReadOnlyList<IDomainEvent> Events { get; }

    public void Acknowledge()
    {
        if (_acknowledged)
            return;

        if (_snapshots.Any(snapshot => !snapshot.Aggregate.DomainEvents.SequenceEqual(
                snapshot.Events, ReferenceEqualityComparer.Instance)))
            throw new InvalidOperationException("Domain events changed after capture. Capture a new batch.");

        foreach (var snapshot in _snapshots)
            snapshot.Aggregate.ClearDomainEvents();

        _acknowledged = true;
    }
}
