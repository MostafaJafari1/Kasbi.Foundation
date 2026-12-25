using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public abstract class BaseCommandDbContext(DbContextOptions options) : DbContext(options)
{
    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureModel(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToArray())
        {
            if (entityType.IsOwned() || entityType.HasSharedClrType)
                continue;

            if (typeof(IAggregateRoot).IsAssignableFrom(entityType.ClrType)
                && (entityType.BaseType is null || !typeof(IAggregateRoot).IsAssignableFrom(entityType.BaseType.ClrType)))
                modelBuilder.Entity(entityType.ClrType).Ignore(nameof(IAggregateRoot.DomainEvents));

            if (entityType.BaseType is null && entityType.ClrType.GetInterfaces().Any(type =>
                    type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEntity<>))
                && entityType.FindProperty(nameof(IEntity<long>.Id)) is not null)
                modelBuilder.Entity(entityType.ClrType).Property(nameof(IEntity<long>.Id)).ValueGeneratedNever();
        }
    }

    protected virtual void ConfigureModel(ModelBuilder modelBuilder)
    {
    }
}
