namespace Kasbi.Foundation.CleanArchitecture.Common.Guards;

public static class Guard
{
    public static GuardClause Against { get; } = new();
}

public sealed class GuardClause
{
    internal GuardClause() { }
}
