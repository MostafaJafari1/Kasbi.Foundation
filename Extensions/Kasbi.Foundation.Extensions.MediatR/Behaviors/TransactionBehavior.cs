using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.Extensions.MediatR.Transactions;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.Behaviors;

public sealed class TransactionBehavior<TRequest, TResponse>(
    IEnumerable<ICommandTransactionFactory> transactionFactories) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ITransactionalCommand
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var factories = transactionFactories.ToArray();

        if (factories.Length != 1)
            throw new InvalidOperationException("Transactional commands require exactly one ICommandTransactionFactory.");

        await using var transaction = await factories[0]
            .BeginAsync(cancellationToken).ConfigureAwait(false);

        var result = await next().ConfigureAwait(false)
            ?? throw new InvalidOperationException("The handler returned a null result.");

        if (result.IsSuccess)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return result;
    }
}
