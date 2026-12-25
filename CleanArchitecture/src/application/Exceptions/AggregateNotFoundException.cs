namespace Kasbi.Foundation.CleanArchitecture.Application.Exceptions;

public sealed class AggregateNotFoundException : Exception
{
    public string Code => "Application.AggregateNotFound";

    public Type AggregateType { get; }

    public object AggregateId { get; }

    public AggregateNotFoundException(
        Type aggregateType,
        object aggregateId)
        : base(CreateMessage(aggregateType, aggregateId))
    {
        AggregateType = aggregateType;
        AggregateId = aggregateId;
    }

    private static string CreateMessage(Type aggregateType, object aggregateId)
    {
        ArgumentNullException.ThrowIfNull(aggregateType);
        ArgumentNullException.ThrowIfNull(aggregateId);

        return $"{aggregateType.Name} with ID '{aggregateId}' was not found.";
    }
}
