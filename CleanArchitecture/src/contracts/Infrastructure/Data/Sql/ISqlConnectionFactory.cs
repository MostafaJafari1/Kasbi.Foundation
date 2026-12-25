using System.Data.Common;
namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;

public interface ISqlConnectionFactory
{
    Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}
