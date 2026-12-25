using System.Runtime.CompilerServices;

namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class CollectionGuardExtensions
{
    public static IReadOnlyCollection<T> NotEmpty<T>(this GuardClause guard, IReadOnlyCollection<T>? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);

        if (value.Count == 0)
            throw new ArgumentException("Collection must not be empty.", parameterName);

        return value;
    }
}
