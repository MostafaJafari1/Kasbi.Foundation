using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public interface IDomainEventPublisher
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}
