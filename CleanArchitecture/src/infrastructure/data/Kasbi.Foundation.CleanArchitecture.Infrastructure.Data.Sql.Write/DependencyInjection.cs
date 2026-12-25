using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public static class DependencyInjection
{
    public static IServiceCollection AddFoundationSqlWrite<TContext>(
        this IServiceCollection services, Action<IServiceProvider, DbContextOptionsBuilder> configure)
        where TContext : BaseCommandDbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);
        services.TryAddSingleton<TimeProvider>(TimeProvider.System);
        services.TryAddScoped<ICurrentUserAccessor, AnonymousCurrentUserAccessor>();
        services.TryAddScoped<AuditSaveChangesInterceptor>();
        services.AddDbContext<TContext>((provider, options) =>
        {
            configure(provider, options);
            options.AddInterceptors(provider.GetRequiredService<AuditSaveChangesInterceptor>());
        });
        services.TryAddScoped<EfUnitOfWork<TContext>>();
        services.TryAddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EfUnitOfWork<TContext>>());
        services.TryAddScoped<ICommandTransactionFactory, EfCommandTransactionFactory<TContext>>();
        services.TryAddScoped<EfDomainEventCollector<TContext>>();
        return services;
    }

    public static IServiceCollection AddFoundationCommandRepository<TContext, TEntity, TId>(
        this IServiceCollection services)
        where TContext : BaseCommandDbContext
        where TEntity : class, IAggregateRoot<TId>
        where TId : notnull
    {
        services.TryAddScoped<IBaseCommandRepository<TEntity, TId>, BaseCommandRepository<TContext, TEntity, TId>>();
        return services;
    }
}
