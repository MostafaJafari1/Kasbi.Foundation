namespace Kasbi.Foundation.CleanArchitecture.Common.Pagination;

public sealed record PageRequest
{
    public PageRequest(int pageNumber = 1, int pageSize = 20)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var offset = ((long)pageNumber - 1) * pageSize;
        if (offset > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page offset exceeds the supported range.");

        PageNumber = pageNumber;
        PageSize = pageSize;
        Offset = (int)offset;
    }

    public int PageNumber { get; }
    public int PageSize { get; }
    public int Offset { get; }
}
