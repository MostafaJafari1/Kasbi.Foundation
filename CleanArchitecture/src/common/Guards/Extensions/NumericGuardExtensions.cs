using System.Runtime.CompilerServices;
using System.Numerics;
namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class NumericGuardExtensions
{
    public static T Positive<T>(this GuardClause guard, T value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumber<T>
    {
        if (!T.IsFinite(value) || value <= T.Zero)
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be finite and greater than zero.");

        return value;
    }

    public static T NonNegative<T>(this GuardClause guard, T value,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumber<T>
    {
        if (!T.IsFinite(value) || value < T.Zero)
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be finite and non-negative.");

        return value;
    }

    public static T InRange<T>(this GuardClause guard, T value, T minimum, T maximum,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumber<T>
    {
        if (!T.IsFinite(minimum) || !T.IsFinite(maximum) || minimum > maximum)
            throw new ArgumentException("Range bounds must be finite and minimum must not exceed maximum.", nameof(maximum));

        if (!T.IsFinite(value) || value < minimum || value > maximum)
            throw new ArgumentOutOfRangeException(parameterName, value, $"Value must be between {minimum} and {maximum}.");

        return value;
    }
}
