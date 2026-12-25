namespace Kasbi.Foundation.CleanArchitecture.Application.Common;

public sealed record Unit
{
    public static readonly Unit Value = new();

    private Unit() { }
}
