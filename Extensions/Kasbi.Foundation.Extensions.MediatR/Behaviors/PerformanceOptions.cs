namespace Kasbi.Foundation.Extensions.MediatR.Behaviors;

public sealed class PerformanceOptions
{
    public PerformanceOptions(TimeSpan slowRequestThreshold)
    {
        if (slowRequestThreshold <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(slowRequestThreshold));

        SlowRequestThreshold = slowRequestThreshold;
    }

    public TimeSpan SlowRequestThreshold { get; }
}
