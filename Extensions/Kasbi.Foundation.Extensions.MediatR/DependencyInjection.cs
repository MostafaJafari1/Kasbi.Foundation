using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using System.Reflection;
using FluentValidation;
using Kasbi.Foundation.Extensions.MediatR.Behaviors;
using Kasbi.Foundation.Extensions.MediatR.Transactions;
using global::MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Kasbi.Foundation.Extensions.MediatR;

public static class DependencyInjection
{
    public static IServiceCollection AddFoundationMediatR(
        this IServiceCollection services, params Assembly[] assemblies)
        => services.AddFoundationMediatR(TimeSpan.FromMilliseconds(500), assemblies);

    public static IServiceCollection AddFoundationMediatR(
        this IServiceCollection services, TimeSpan slowRequestThreshold, params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        if (assemblies.Length == 0 || assemblies.Any(assembly => assembly is null))
            throw new ArgumentException("At least one valid application assembly is required.", nameof(assemblies));

        var distinctAssemblies = assemblies.Distinct().ToArray();
        services.AddLogging();
        services.TryAddScoped<IDomainEventPublisher, CQRS.Events.MediatRDomainEventPublisher>();
        services.TryAddSingleton(new PerformanceOptions(slowRequestThreshold));
        services.AddValidatorsFromAssemblies(distinctAssemblies, ServiceLifetime.Transient, includeInternalTypes: true);
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssemblies(distinctAssemblies));

        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>)));
        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>)));
        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)));
        services.TryAddEnumerable(ServiceDescriptor.Transient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>)));

        return services;
    }

    public static IServiceCollection AddFoundationMediatRTransactions<TFactory>(this IServiceCollection services)
        where TFactory : class, ICommandTransactionFactory
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<ICommandTransactionFactory, TFactory>();

        return services;
    }
}
