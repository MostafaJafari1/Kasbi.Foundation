namespace Kasbi.Foundation.Extensions.MediatR.Transactions;

public interface ICommandTransactionFactory
{
    Task<ICommandTransaction> BeginAsync(CancellationToken cancellationToken);
}
