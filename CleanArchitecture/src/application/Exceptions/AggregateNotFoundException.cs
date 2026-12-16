namespace Kasbi.Foundation.CleanArchitecture.Application.Exceptions;

public sealed class AggregateNotFoundException : Exception
{
    public string Code => "Application.AggregateNotFound";

    public Type AggregateType { get; }

    public object AggregateId { get; }

    public AggregateNotFoundException(
        Type aggregateType,
        object aggregateId)
        : base($"{aggregateType.Name} with ID '{aggregateId}' was not found.")
    {
        AggregateType = aggregateType;
        AggregateId = aggregateId;
    }
}