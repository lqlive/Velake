using Microsoft.EntityFrameworkCore;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.EntityFrameworkCore;

public class CatalogStore<TKey>(VelakeDbContext<TKey> context) : ICatalogStore<TKey>
    where TKey : IEquatable<TKey>
{
    public Task CreateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken)
    {
        context.Catalogs.Add(catalog);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken)
    {
        context.Catalogs.Update(catalog).Property(c => c.WorkspaceId).IsModified = false;
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Catalog<TKey> catalog, CancellationToken cancellationToken)
    {
        context.Catalogs.Remove(catalog);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Catalog<TKey>?> FindByIdAsync(TKey workspaceId, TKey catalogId, CancellationToken cancellationToken) =>
        InWorkspace(workspaceId).SingleOrDefaultAsync(c => c.Id.Equals(catalogId), cancellationToken);

    public Task<Catalog<TKey>?> FindByNameAsync(TKey workspaceId, string name, CancellationToken cancellationToken) =>
        InWorkspace(workspaceId).SingleOrDefaultAsync(c => c.Name == name, cancellationToken);

    public Task<PagedCollection<Catalog<TKey>>> ListAsync(
        TKey workspaceId, PageOptions options, CancellationToken cancellationToken) =>
        InWorkspace(workspaceId).AsNoTracking().OrderBy(c => c.Name).ToPageAsync(options, cancellationToken);

    private IQueryable<Catalog<TKey>> InWorkspace(TKey workspaceId) =>
        context.Catalogs.Where(c => c.WorkspaceId.Equals(workspaceId));
}
