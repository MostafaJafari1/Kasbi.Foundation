using System.Text.Json;
using Kasbi.Foundation.CleanArchitecture.Common.Pagination;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Common.Tests.Pagination;

public sealed class PaginationTests
{
    [Fact]
    public void PageRequest_calculates_zero_based_offset()
    {
        Assert.Equal(0, new PageRequest().Offset);
        Assert.Equal(40, new PageRequest(3, 20).Offset);
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(0, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PageRequest(int.MaxValue, 20));
    }

    [Fact]
    public void PagedResult_calculates_metadata_and_snapshots_items()
    {
        var items = new List<int> { 21, 22 };
        var result = new PagedResult<int>(items, new PageRequest(2, 20), 22);
        items.Clear();

        Assert.Equal(new[] { 21, 22 }, result.Items);
        Assert.Equal(2L, result.TotalPages);
        Assert.Equal(22L, result.TotalCount);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
        Assert.Throws<NotSupportedException>(() => ((IList<int>)result.Items).Clear());
    }

    [Fact]
    public void PagedResult_supports_json_round_trip()
    {
        var page = new PagedResult<int>(new[] { 1, 2 }, new PageRequest(1, 2), 3);
        var restored = Assert.IsType<PagedResult<int>>(
            JsonSerializer.Deserialize<PagedResult<int>>(JsonSerializer.Serialize(page)));

        Assert.Equal(page.Items, restored.Items);
        Assert.Equal(3L, restored.TotalCount);
        Assert.Equal(2L, restored.TotalPages);
        Assert.True(restored.HasNextPage);
    }

    [Fact]
    public void Empty_results_and_large_totals_are_supported()
    {
        var empty = new PagedResult<int>(Array.Empty<int>(), new PageRequest(), 0);
        Assert.Equal(0L, empty.TotalPages);
        Assert.False(empty.HasNextPage);
        Assert.False(empty.HasPreviousPage);

        var large = new PagedResult<int>(Array.Empty<int>(), new PageRequest(1, 1), long.MaxValue);
        Assert.Equal(long.MaxValue, large.TotalPages);
        Assert.True(large.HasNextPage);
        Assert.Throws<ArgumentOutOfRangeException>(() => new PagedResult<int>(Array.Empty<int>(), new PageRequest(), -1));
        Assert.Throws<ArgumentException>(() => new PagedResult<int>(new[] { 1, 2 }, new PageRequest(1, 1), 2));
    }
}
