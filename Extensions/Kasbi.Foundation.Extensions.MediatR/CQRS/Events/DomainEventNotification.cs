using Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Events;

public sealed record DomainEventNotification<TEvent>(TEvent DomainEvent) : INotification
    where TEvent : IDomainEvent;
