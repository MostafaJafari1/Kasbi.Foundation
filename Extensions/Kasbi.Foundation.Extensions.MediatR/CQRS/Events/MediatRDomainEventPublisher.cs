using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Events;

public sealed class MediatRDomainEventPublisher(IPublisher publisher) : IDomainEventPublisher
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
        => publisher.PublishDomainEventAsync(domainEvent, cancellationToken);
}
