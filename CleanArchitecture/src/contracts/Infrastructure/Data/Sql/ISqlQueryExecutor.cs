namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;

public interface ISqlQueryExecutor
{
    Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters = null,
        CancellationToken cancellationToken = default);

    Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters = null,
        CancellationToken cancellationToken = default);
}
