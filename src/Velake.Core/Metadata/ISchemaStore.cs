using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public interface ISchemaStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Schema<TKey> schema, CancellationToken cancellationToken);
    Task DeleteAsync(Schema<TKey> schema, CancellationToken cancellationToken);
    Task<Schema<TKey>?> FindByIdAsync(TKey catalogId, TKey schemaId, CancellationToken cancellationToken);
    Task<Schema<TKey>?> FindByNameAsync(TKey catalogId, string name, CancellationToken cancellationToken);
    Task<PagedCollection<Schema<TKey>>> ListAsync(TKey catalogId, PageOptions options, CancellationToken cancellationToken);
}
