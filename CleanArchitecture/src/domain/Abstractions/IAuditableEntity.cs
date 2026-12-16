namespace Kasbi.Foundation.CleanArchitecture.Domain.Abstractions;

public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; }

    string? CreatedBy { get; }

    DateTimeOffset? LastModifiedAt { get; }

    string? LastModifiedBy { get; }
}