using Microsoft.EntityFrameworkCore;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.EntityFrameworkCore;

public class TableStore<TKey>(VelakeDbContext<TKey> context) : ITableStore<TKey>
    where TKey : IEquatable<TKey>
{
    public Task CreateAsync(Table<TKey> table, CancellationToken cancellationToken)
    {
        context.Tables.Add(table);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Table<TKey> table, CancellationToken cancellationToken)
    {
        context.Tables.Remove(table);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Table<TKey>?> FindByIdAsync(TKey schemaId, TKey tableId, CancellationToken cancellationToken) =>
        InSchema(schemaId).SingleOrDefaultAsync(t => t.Id.Equals(tableId), cancellationToken);

    public Task<Table<TKey>?> FindByNameAsync(TKey schemaId, string name, CancellationToken cancellationToken) =>
        InSchema(schemaId).SingleOrDefaultAsync(t => t.Name == name, cancellationToken);

    public Task<PagedCollection<Table<TKey>>> ListAsync(
        TKey schemaId, PageOptions options, CancellationToken cancellationToken) =>
        InSchema(schemaId).OrderBy(t => t.Name).ToPageAsync(options, cancellationToken);

    private IQueryable<Table<TKey>> InSchema(TKey schemaId) =>
        context.Tables.AsNoTracking()
            .Where(t => t.SchemaId.Equals(schemaId))
            .Include(t => t.Columns.OrderBy(c => c.OrdinalPosition));
}
