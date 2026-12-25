using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public interface IBaseCommandRepository<TEntity, TId>
    where TEntity : class, IAggregateRoot<TId>
    where TId : notnull
{
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Remove(TEntity entity);
}
