using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public sealed class EfCommandTransactionFactory<TContext>(TContext context)
    : ICommandTransactionFactory
    where TContext : BaseCommandDbContext
{
    public async Task<ICommandTransaction> BeginAsync(CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is not null || System.Transactions.Transaction.Current is not null)
            throw new InvalidOperationException("Nested or ambient transactions are not supported.");

        if (context.Database.CreateExecutionStrategy().RetriesOnFailure)
            throw new InvalidOperationException("An explicit transaction requires a non-retrying execution strategy. Do not retry handlers implicitly.");

        var transaction = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        return new EfCommandTransaction(context, transaction);
    }

    private sealed class EfCommandTransaction(TContext context, IDbContextTransaction transaction)
        : ICommandTransaction
    {
        private bool _committed;
        private bool _disposed;

        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_committed)
                throw new InvalidOperationException("The transaction has already committed.");

            await new EfUnitOfWork<TContext>(context).SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            _committed = true;
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            _disposed = true;
            try
            {
                if (!_committed)
                    await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
            }
            finally
            {
                try
                {
                    await transaction.DisposeAsync().ConfigureAwait(false);
                }
                finally
                {
                    if (!_committed)
                        context.ChangeTracker.Clear();
                }
            }
        }
    }
}
