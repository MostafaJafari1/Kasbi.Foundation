using System.Runtime.CompilerServices;

namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class ObjectGuardExtensions
{
    public static T NotNull<T>(this GuardClause guard, T? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);
        return value;
    }
}
