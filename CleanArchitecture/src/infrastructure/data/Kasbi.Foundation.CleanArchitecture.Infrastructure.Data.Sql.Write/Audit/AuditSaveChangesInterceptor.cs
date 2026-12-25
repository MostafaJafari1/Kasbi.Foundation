using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public sealed class AuditSaveChangesInterceptor(TimeProvider clock, ICurrentUserAccessor currentUser)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Apply(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Apply(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Apply(DbContext? context)
    {
        if (context is null)
            return;

        var now = clock.GetUtcNow();
        var user = currentUser.UserId;
        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(nameof(IAuditableEntity.CreatedAt)).CurrentValue = now;
                entry.Property(nameof(IAuditableEntity.CreatedBy)).CurrentValue = user;
                entry.Property(nameof(IAuditableEntity.LastModifiedAt)).CurrentValue = null;
                entry.Property(nameof(IAuditableEntity.LastModifiedBy)).CurrentValue = null;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(IAuditableEntity.CreatedAt)).IsModified = false;
                entry.Property(nameof(IAuditableEntity.CreatedBy)).IsModified = false;
                entry.Property(nameof(IAuditableEntity.LastModifiedAt)).CurrentValue = now;
                entry.Property(nameof(IAuditableEntity.LastModifiedBy)).CurrentValue = user;
            }
        }
    }
}
