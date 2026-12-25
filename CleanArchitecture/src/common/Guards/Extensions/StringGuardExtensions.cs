using System.Runtime.CompilerServices;

namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class StringGuardExtensions
{
    public static string NullOrWhiteSpace(this GuardClause guard, string? value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }

    public static string MaxLength(this GuardClause guard, string? value, int maxLength,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);
        ArgumentNullException.ThrowIfNull(value, parameterName);

        if (value.Length > maxLength)
            throw new ArgumentException($"Value must not exceed {maxLength} characters.", parameterName);

        return value;
    }
}
