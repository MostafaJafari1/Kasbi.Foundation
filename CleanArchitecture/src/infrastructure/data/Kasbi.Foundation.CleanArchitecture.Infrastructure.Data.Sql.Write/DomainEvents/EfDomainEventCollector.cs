using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Write;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public sealed class EfDomainEventCollector<TContext>(TContext context)
    where TContext : BaseCommandDbContext
{
    public DomainEventBatch Capture()
        => new(context.ChangeTracker.Entries<IAggregateRoot>().Select(entry => entry.Entity));
}
