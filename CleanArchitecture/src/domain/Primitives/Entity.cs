using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Primitives;

/// <summary>
/// An entity with an immutable, application-assigned identity.
/// Identity is scoped to the concrete entity type.
/// </summary>
/// <typeparam name="TId">
/// A non-default identifier with stable value equality and hashing.
/// </typeparam>
public abstract class Entity<TId> : IEntity<TId>, IEquatable<Entity<TId>>
    where TId : notnull
{
    protected Entity(TId id)
    {
        ArgumentNullException.ThrowIfNull(id);

        if (EqualityComparer<TId>.Default.Equals(id, default!) ||
            id is string text && string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Entity identity cannot be default or blank.", nameof(id));
        }

        Id = id;
    }

    public TId Id { get; private set; }

    public bool Equals(Entity<TId>? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || GetType() != other.GetType())
            return false;

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public sealed override bool Equals(object? obj)
        => obj is Entity<TId> other && Equals(other);

    public sealed override int GetHashCode()
        => HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
        => object.Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
        => !object.Equals(left, right);
}
