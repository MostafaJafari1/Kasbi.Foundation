namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public interface ICommandTransactionFactory
{
    Task<ICommandTransaction> BeginAsync(CancellationToken cancellationToken);
}
