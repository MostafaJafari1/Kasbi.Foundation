using Dapper;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;

public sealed class SqlQueryExecutor : ISqlQueryExecutor
{
    private readonly ISqlConnectionFactory _factory;
    private readonly int? _commandTimeout;

    public SqlQueryExecutor(ISqlConnectionFactory factory, int? commandTimeout = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        if (commandTimeout is <= 0)
            throw new ArgumentOutOfRangeException(nameof(commandTimeout));

        _factory = factory;
        _commandTimeout = commandTimeout;
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);
        await using var connection = await _factory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var rows = await connection.QueryAsync<T>(new CommandDefinition(sql, parameters,
            commandTimeout: _commandTimeout, cancellationToken: cancellationToken)).ConfigureAwait(false);
        return rows.ToArray();
    }

    public async Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);
        await using var connection = await _factory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        return await connection.QuerySingleOrDefaultAsync<T>(new CommandDefinition(sql, parameters,
            commandTimeout: _commandTimeout, cancellationToken: cancellationToken)).ConfigureAwait(false);
    }
}
