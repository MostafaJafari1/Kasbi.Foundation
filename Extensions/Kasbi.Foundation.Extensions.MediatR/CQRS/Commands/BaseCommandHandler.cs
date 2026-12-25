using Kasbi.Foundation.CleanArchitecture.Common;
using Core = Kasbi.Foundation.CleanArchitecture.Application.CQRS.Commands;
using global::MediatR;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Commands;

public abstract class BaseCommandHandler<TCommand>(ILogger logger)
    : Core.BaseCommandHandler<TCommand>(logger), IRequestHandler<TCommand, Result>
    where TCommand : ICommand
{
}

public abstract class BaseCommandHandler<TCommand, TResult>(ILogger logger)
    : Core.BaseCommandHandler<TCommand, TResult>(logger), IRequestHandler<TCommand, Result<TResult>>
    where TCommand : ICommand<TResult>
{
}
