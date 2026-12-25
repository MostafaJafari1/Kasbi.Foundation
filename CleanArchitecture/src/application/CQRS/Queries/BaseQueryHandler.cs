using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS.Queries;

public abstract class BaseQueryHandler<TQuery, TResult> : IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    protected readonly ILogger Logger;

    protected BaseQueryHandler(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    public Task<Result<TResult>> Handle(TQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return HandlerExecution.ExecuteRequestAsync(
            Logger, "Query", typeof(TQuery).Name,
            () => HandleAsync(query, cancellationToken), cancellationToken);
    }

    protected abstract Task<Result<TResult>> HandleAsync(
        TQuery query, CancellationToken cancellationToken);
}
