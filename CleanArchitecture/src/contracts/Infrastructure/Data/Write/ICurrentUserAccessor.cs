namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public interface ICurrentUserAccessor
{
    string? UserId { get; }
}
