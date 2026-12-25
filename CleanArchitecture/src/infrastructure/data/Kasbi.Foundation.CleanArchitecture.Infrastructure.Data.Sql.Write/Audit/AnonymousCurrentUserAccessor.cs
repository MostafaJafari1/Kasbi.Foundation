using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;

public sealed class AnonymousCurrentUserAccessor : ICurrentUserAccessor
{
    public string? UserId => null;
}
