using Velake.Core.Pagination;

namespace Velake.Core.Authorization;

/// <summary>Manages direct relationships, including membership and resource hierarchy.</summary>
public interface IRelationStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(
        ResourceReference<TKey> resource,
        Relation relation,
        CancellationToken cancellationToken);

    /// <summary>Creates the initial relationships of a new resource together.</summary>
    Task CreateAsync(
        ResourceReference<TKey> resource,
        IReadOnlyList<Relation> relations,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        ResourceReference<TKey> resource,
        Relation relation,
        CancellationToken cancellationToken);

    Task<PagedCollection<Relation>> ListAsync(
        ResourceReference<TKey> resource,
        string? relationName,
        PageOptions options,
        CancellationToken cancellationToken);
}
