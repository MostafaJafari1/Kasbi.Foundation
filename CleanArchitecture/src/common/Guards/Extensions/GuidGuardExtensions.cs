using System.Runtime.CompilerServices;

namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class GuidGuardExtensions
{
    public static Guid NotEmpty(this GuardClause guard, Guid value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Identifier must not be empty.", parameterName);

        return value;
    }
}
