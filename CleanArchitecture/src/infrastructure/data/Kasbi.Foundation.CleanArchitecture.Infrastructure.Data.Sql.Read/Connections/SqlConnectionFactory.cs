using System.Data.Common;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;

public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly DbProviderFactory _provider;
    private readonly string _connectionString;

    public SqlConnectionFactory(DbProviderFactory provider, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _provider = provider;
        _connectionString = connectionString;
    }

    public async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var connection = _provider.CreateConnection()
            ?? throw new InvalidOperationException("The provider could not create a connection.");

        try
        {
            connection.ConnectionString = _connectionString;
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
