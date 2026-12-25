using System.Data.Common;
using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Sql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;

public static class DependencyInjection
{
    public static IServiceCollection AddFoundationSqlRead(this IServiceCollection services,
        DbProviderFactory provider, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        var factory = new SqlConnectionFactory(provider, connectionString);

        services.TryAddSingleton<ISqlConnectionFactory>(factory);
        return services;
    }
}
