using Kasbi.Foundation.CleanArchitecture.Common;

namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;

public interface IQueryHandler<in TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    Task<Result<TResult>> Handle(TQuery query, CancellationToken cancellationToken);

    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
        => Handle(query, cancellationToken);
}
