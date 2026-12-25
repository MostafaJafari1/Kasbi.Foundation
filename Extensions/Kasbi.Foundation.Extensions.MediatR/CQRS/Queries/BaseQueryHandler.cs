using Kasbi.Foundation.CleanArchitecture.Common;
using Core = Kasbi.Foundation.CleanArchitecture.Application.CQRS.Queries;
using global::MediatR;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Queries;

public abstract class BaseQueryHandler<TQuery, TResult>(ILogger logger)
    : Core.BaseQueryHandler<TQuery, TResult>(logger), IRequestHandler<TQuery, Result<TResult>>
    where TQuery : IQuery<TResult>
{
}
