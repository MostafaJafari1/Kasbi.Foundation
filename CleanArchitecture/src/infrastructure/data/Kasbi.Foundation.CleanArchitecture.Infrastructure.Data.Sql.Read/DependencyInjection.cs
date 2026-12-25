using System.Data.Common;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;

public static class DependencyInjection
{
    public static IServiceCollection AddFoundationSqlRead(this IServiceCollection services,
        DbProviderFactory provider, string connectionString, int? commandTimeout = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var factory = new SqlConnectionFactory(provider, connectionString);
        if (commandTimeout is <= 0)
            throw new ArgumentOutOfRangeException(nameof(commandTimeout));

        services.TryAddSingleton<ISqlConnectionFactory>(factory);
        services.TryAddSingleton<ISqlQueryExecutor>(sp =>
            new SqlQueryExecutor(sp.GetRequiredService<ISqlConnectionFactory>(), commandTimeout));
        return services;
    }
}
