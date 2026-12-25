using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS.Commands;

public abstract class BaseCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    protected readonly ILogger Logger;

    protected BaseCommandHandler(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    public Task<Result<TResult>> Handle(TCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        return HandlerExecution.ExecuteRequestAsync(
            () => HandleAsync(command, cancellationToken), cancellationToken);
    }

    protected abstract Task<Result<TResult>> HandleAsync(
        TCommand command, CancellationToken cancellationToken);
}

public abstract class BaseCommandHandler<TCommand> : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    protected readonly ILogger Logger;

    protected BaseCommandHandler(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    public Task<Result> Handle(TCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        return HandlerExecution.ExecuteRequestAsync(
            () => HandleAsync(command, cancellationToken), cancellationToken);
    }

    protected abstract Task<Result> HandleAsync(
        TCommand command, CancellationToken cancellationToken);
}
