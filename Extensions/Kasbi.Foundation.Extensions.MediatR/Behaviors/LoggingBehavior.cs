using Kasbi.Foundation.CleanArchitecture.Common;
using global::MediatR;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.Extensions.MediatR.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var messageType = typeof(TRequest).FullName ?? typeof(TRequest).Name;

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            logger.LogDebug("Executing {RequestType}", messageType);

            var result = await next().ConfigureAwait(false)
                ?? throw new InvalidOperationException("The handler returned a null result.");

            if (result.IsSuccess)
                logger.LogDebug("Completed {RequestType}", messageType);
            else
                logger.LogInformation("Rejected {RequestType} with {ErrorCode} ({ErrorCount} errors)",
                    messageType, result.Error.Code, result.Errors.Count);

            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("Cancelled {RequestType}", messageType);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed {RequestType}", messageType);
            throw;
        }
    }
}
