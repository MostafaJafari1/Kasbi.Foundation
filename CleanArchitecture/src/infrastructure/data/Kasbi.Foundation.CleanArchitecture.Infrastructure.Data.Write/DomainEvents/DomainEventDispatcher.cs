using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Write;

public sealed class DomainEventDispatcher(IDomainEventPublisher publisher)
{
    public async Task DispatchAsync(DomainEventBatch batch, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(batch);
        foreach (var domainEvent in batch.Events)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await publisher.PublishAsync(domainEvent, cancellationToken).ConfigureAwait(false);
        }
    }
}
