namespace Velake.Core.Pagination;

public sealed record PagedCollection<T>(
    IReadOnlyList<T> Items,
    string? NextPageToken = null);
