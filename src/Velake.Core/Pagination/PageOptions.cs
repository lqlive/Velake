namespace Velake.Core.Pagination;

public sealed record PageOptions(
    int PageSize = 50,
    string? PageToken = null)
{
    public int GetPageSize()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(PageSize);
        return PageSize == 0 ? 50 : Math.Min(PageSize, 1000);
    }
}
