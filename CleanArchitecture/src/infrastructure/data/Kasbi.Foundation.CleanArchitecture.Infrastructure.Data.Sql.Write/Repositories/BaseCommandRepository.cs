using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public class BaseCommandRepository<TContext, TEntity, TId>(TContext context)
    : IBaseCommandRepository<TEntity, TId>
    where TContext : BaseCommandDbContext
    where TEntity : class, IAggregateRoot<TId>
    where TId : notnull
{
    protected DbSet<TEntity> Entities => context.Set<TEntity>();

    protected virtual IQueryable<TEntity> Query => Entities.AsTracking();

    public virtual Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
        => Query.SingleOrDefaultAsync(
            entity => EF.Property<TId>(entity, nameof(IEntity<TId>.Id)).Equals(id),
            cancellationToken);

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await Entities.AddAsync(entity, cancellationToken).ConfigureAwait(false);
    }

    public virtual void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Entities.Remove(entity);
    }
}
