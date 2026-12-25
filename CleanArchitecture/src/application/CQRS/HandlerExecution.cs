using System.Diagnostics;
using Kasbi.Foundation.CleanArchitecture.Common;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.CleanArchitecture.Application.CQRS;

internal static class HandlerExecution
{
    internal static async Task<TResponse> ExecuteRequestAsync<TResponse>(
        Func<Task<TResponse>> execute, CancellationToken cancellationToken)
        where TResponse : Result
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await execute().ConfigureAwait(false)
            ?? throw new InvalidOperationException("The handler returned a null result.");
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
