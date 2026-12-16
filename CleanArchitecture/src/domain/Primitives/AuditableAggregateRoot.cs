using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Primitives.AggregateRoots;

public abstract class AuditableAggregateRoot<TId>
    : AggregateRoot<TId>, IAuditableEntity
    where TId : notnull
{
    protected AuditableAggregateRoot(TId id) : base(id)
    {
    }

    public DateTimeOffset CreatedAt { get; private set; }

    public string? CreatedBy { get; private set; }

    public DateTimeOffset? LastModifiedAt { get; private set; }

    public string? LastModifiedBy { get; private set; }
}