using Kasbi.Foundation.CleanArchitecture.Common.Guards;
using Kasbi.Foundation.CleanArchitecture.Common.Guards.Extensions;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Common.Tests.Guards;

public sealed class GuardTests
{
    [Fact]
    public void Null_and_whitespace_are_rejected_with_the_argument_name()
    {
        string? name = null;
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => Guard.Against.NotNull(name)).ParamName);
        name = "  ";
        Assert.Equal("name", Assert.Throws<ArgumentException>(() => Guard.Against.NullOrWhiteSpace(name)).ParamName);
        Assert.Equal("Kasbi", Guard.Against.NullOrWhiteSpace("Kasbi"));
    }

    [Fact]
    public void MaxLength_accepts_boundary_and_rejects_invalid_values()
    {
        Assert.Equal("abc", Guard.Against.MaxLength("abc", 3));
        Assert.Throws<ArgumentException>(() => Guard.Against.MaxLength("abcd", 3));
        Assert.Throws<ArgumentNullException>(() => Guard.Against.MaxLength(null, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.MaxLength("", -1));
    }

    [Fact]
    public void Numeric_guards_distinguish_zero_and_positive_values()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Positive(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Positive(-1L));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.NonNegative(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Positive(double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Positive(double.PositiveInfinity));
        Assert.Equal(0m, Guard.Against.NonNegative(0m));
        Assert.Equal(12.5m, Guard.Against.Positive(12.5m));
    }

    [Fact]
    public void Range_includes_endpoints_and_validates_bounds()
    {
        Assert.Equal(1, Guard.Against.InRange(1, 1, 10));
        Assert.Equal(10, Guard.Against.InRange(10, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.InRange(11, 1, 10));
        Assert.Throws<ArgumentException>(() => Guard.Against.InRange(5, 10, 1));
    }

    [Fact]
    public void Empty_identifiers_and_collections_are_rejected()
    {
        Assert.Throws<ArgumentException>(() => Guard.Against.NotEmpty(Guid.Empty));
        var id = Guid.NewGuid();
        Assert.Equal(id, Guard.Against.NotEmpty(id));
        Assert.Throws<ArgumentException>(() => Guard.Against.NotEmpty(Array.Empty<int>()));
        Assert.Throws<ArgumentNullException>(() => Guard.Against.NotEmpty<int>(null));
        var values = new[] { 1 };
        Assert.Same(values, Guard.Against.NotEmpty(values));
    }

    [Fact]
    public void Future_date_uses_explicit_reference_time()
    {
        var now = new DateTimeOffset(2026, 12, 25, 0, 0, 0, TimeSpan.Zero);
        Assert.Equal(now.AddMinutes(1), Guard.Against.InFuture(now.AddMinutes(1), now));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.InFuture(now, now));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.InFuture(now.AddMinutes(-1), now));
    }
}
