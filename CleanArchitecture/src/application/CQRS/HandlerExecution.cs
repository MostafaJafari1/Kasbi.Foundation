using System.Diagnostics;
using Kasbi.Foundation.CleanArchitecture.Common;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS;

internal static class HandlerExecution
{
    internal static async Task<Result<TResult>> ExecuteRequestAsync<TResult>(
        ILogger logger, string kind, string messageType,
        Func<Task<Result<TResult>>> execute, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            logger.LogDebug("Executing {HandlerKind} {MessageType}", kind, messageType);

            var result = await execute().ConfigureAwait(false)
                ?? throw new InvalidOperationException("The handler returned a null result.");

            var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

            if (result.IsSuccess)
                logger.LogDebug("Completed {HandlerKind} {MessageType} in {ElapsedMs} ms",
                    kind, messageType, elapsed);
            else
                logger.LogInformation("Rejected {HandlerKind} {MessageType} with {ErrorCode} ({ErrorCount} errors) in {ElapsedMs} ms",
                    kind, messageType, result.Error.Code, result.Errors.Count, elapsed);

            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("Cancelled {HandlerKind} {MessageType} in {ElapsedMs} ms",
                kind, messageType, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed {HandlerKind} {MessageType} in {ElapsedMs} ms",
                kind, messageType, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
    }

    internal static async Task ExecuteEventAsync(
        ILogger logger, string kind, string messageType, Guid eventId,
        Func<Task> execute, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            logger.LogDebug("Processing {HandlerKind} {MessageType} ({EventId})",
                kind, messageType, eventId);

            await execute().ConfigureAwait(false);

            logger.LogDebug("Completed {HandlerKind} {MessageType} ({EventId}) in {ElapsedMs} ms",
                kind, messageType, eventId, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("Cancelled {HandlerKind} {MessageType} ({EventId}) in {ElapsedMs} ms",
                kind, messageType, eventId, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed {HandlerKind} {MessageType} ({EventId}) in {ElapsedMs} ms",
                kind, messageType, eventId, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
    }
}
