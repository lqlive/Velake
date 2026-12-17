using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Velake.Core.Pagination;

namespace Velake.EntityFrameworkCore;

internal static class QueryExtensions
{
    internal static async Task<PagedCollection<T>> ToPageAsync<T>(
        this IOrderedQueryable<T> query, PageOptions options, CancellationToken cancellationToken)
    {
        var size = options.GetPageSize();
        int.TryParse(options.PageToken, NumberStyles.None, CultureInfo.InvariantCulture, out var offset);

        var items = await query.Skip(offset).Take(size + 1).ToListAsync(cancellationToken);
        if (items.Count <= size)
        {
            return new PagedCollection<T>(items);
        }

        items.RemoveAt(size);
        return new PagedCollection<T>(items, (offset + size).ToString(CultureInfo.InvariantCulture));
    }
}
