namespace Velake.Core.Pagination;

public sealed record PageOptions(
    int PageSize = 50,
    string? PageToken = null);
