using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public interface ICatalogStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
    Task UpdateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
    Task DeleteAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
    Task<Catalog<TKey>?> FindByIdAsync(TKey workspaceId, TKey catalogId, CancellationToken cancellationToken);
    Task<Catalog<TKey>?> FindByNameAsync(TKey workspaceId, string name, CancellationToken cancellationToken);
    Task<PagedCollection<Catalog<TKey>>> ListAsync(TKey workspaceId, PageOptions options, CancellationToken cancellationToken);
}
