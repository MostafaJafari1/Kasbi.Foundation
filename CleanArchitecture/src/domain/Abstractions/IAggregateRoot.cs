namespace Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}

public interface IAggregateRoot<out TId>
    : IAggregateRoot, IEntity<TId>
    where TId : notnull
{
}