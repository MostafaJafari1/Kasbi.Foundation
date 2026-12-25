using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Microsoft.EntityFrameworkCore;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public sealed class EfUnitOfWork<TContext>(TContext context) : IUnitOfWork
    where TContext : BaseCommandDbContext
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException("The data was changed or removed by another operation.", exception);
        }
    }
}
