namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
