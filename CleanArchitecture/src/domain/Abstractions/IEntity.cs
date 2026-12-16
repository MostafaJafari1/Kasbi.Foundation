namespace Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

public interface IEntity<out TId> where TId : notnull
{
    TId Id { get; }
}
