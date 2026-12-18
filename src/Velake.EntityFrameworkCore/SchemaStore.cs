using Microsoft.EntityFrameworkCore;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.EntityFrameworkCore;

public class SchemaStore<TKey>(VelakeDbContext<TKey> context) : ISchemaStore<TKey>
    where TKey : IEquatable<TKey>
{
    public Task CreateAsync(Schema<TKey> schema, CancellationToken cancellationToken)
    {
        context.Schemas.Add(schema);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Schema<TKey> schema, CancellationToken cancellationToken)
    {
        context.Schemas.Remove(schema);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Schema<TKey>?> FindByIdAsync(TKey catalogId, TKey schemaId, CancellationToken cancellationToken) =>
        InCatalog(catalogId).SingleOrDefaultAsync(s => s.Id.Equals(schemaId), cancellationToken);

    public Task<Schema<TKey>?> FindByNameAsync(TKey catalogId, string name, CancellationToken cancellationToken) =>
        InCatalog(catalogId).SingleOrDefaultAsync(s => s.Name == name, cancellationToken);

    public Task<PagedCollection<Schema<TKey>>> ListAsync(
        TKey catalogId, PageOptions options, CancellationToken cancellationToken) =>
        InCatalog(catalogId).AsNoTracking().OrderBy(s => s.Name).ToPageAsync(options, cancellationToken);

    private IQueryable<Schema<TKey>> InCatalog(TKey catalogId) =>
        context.Schemas.Where(s => s.CatalogId.Equals(catalogId));
}
