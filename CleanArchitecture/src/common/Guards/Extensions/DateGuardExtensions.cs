using System.Runtime.CompilerServices;

namespace Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;

public static class DateGuardExtensions
{
    public static DateTimeOffset InFuture(this GuardClause guard, DateTimeOffset value, DateTimeOffset now,
        [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= now)
            throw new ArgumentOutOfRangeException(parameterName, value, "Date must be in the future.");

        return value;
    }
}
