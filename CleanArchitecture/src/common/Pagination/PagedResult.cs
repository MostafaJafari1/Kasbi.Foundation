using System.Text.Json.Serialization;

namespace Kasbi.Foundation.CleanArchitecture.Common.Pagination;

public sealed class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, PageRequest page, long totalCount)
        : this(items, (page ?? throw new ArgumentNullException(nameof(page))).PageNumber, page.PageSize, totalCount)
    {
    }

    [JsonConstructor]
    public PagedResult(IReadOnlyList<T> items, int pageNumber, int pageSize, long totalCount)
    {
        var page = new PageRequest(pageNumber, pageSize);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        var snapshot = items.ToArray();
        if (snapshot.Length > page.PageSize)
            throw new ArgumentException("The number of items exceeds the page size.", nameof(items));

        Items = Array.AsReadOnly(snapshot);
        PageNumber = page.PageNumber;
        PageSize = page.PageSize;
        TotalCount = totalCount;
    }

    public IReadOnlyList<T> Items { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public long TotalCount { get; }
    public long TotalPages => TotalCount / PageSize + (TotalCount % PageSize == 0 ? 0 : 1);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
