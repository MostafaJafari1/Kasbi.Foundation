using System.Diagnostics;
using Kasbi.Foundation.CleanArchitecture.Common;
using global::MediatR;
using Microsoft.Extensions.Logging;

namespace Kasbi.Foundation.Extensions.MediatR.Behaviors;

public sealed class PerformanceBehavior<TRequest, TResponse>(
    ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
    PerformanceOptions options) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var started = Stopwatch.GetTimestamp();

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await next().ConfigureAwait(false);
        }
        finally
        {
            var elapsed = Stopwatch.GetElapsedTime(started);
            if (elapsed >= options.SlowRequestThreshold)
                logger.LogWarning("Slow request {RequestType} took {ElapsedMs} ms (threshold {ThresholdMs} ms)",
                    typeof(TRequest).Name, elapsed.TotalMilliseconds, options.SlowRequestThreshold.TotalMilliseconds);
            else
                logger.LogDebug("Request {RequestType} took {ElapsedMs} ms",
                    typeof(TRequest).Name, elapsed.TotalMilliseconds);
        }
    }
}
