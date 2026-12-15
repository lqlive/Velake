using Velake.Stores;

namespace Velake.Core.Metadata;

public interface ICatalogStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
    Task UpdateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
    Task DeleteAsync(Catalog<TKey> catalog, CancellationToken cancellationToken);
}
