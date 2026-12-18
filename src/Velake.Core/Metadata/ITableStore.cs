using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public interface ITableStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Table<TKey> table, CancellationToken cancellationToken);
    Task DeleteAsync(Table<TKey> table, CancellationToken cancellationToken);
    Task<Table<TKey>?> FindByIdAsync(TKey schemaId, TKey tableId, CancellationToken cancellationToken);
    Task<Table<TKey>?> FindByNameAsync(TKey schemaId, string name, CancellationToken cancellationToken);
    Task<PagedCollection<Table<TKey>>> ListAsync(TKey schemaId, PageOptions options, CancellationToken cancellationToken);
}
