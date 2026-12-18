using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Authorization;

/// <summary>Stores direct permission grants on resources.</summary>
public interface IPermissionStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Permission<TKey> permission, CancellationToken cancellationToken);
    Task DeleteAsync(Permission<TKey> permission, CancellationToken cancellationToken);

    Task<Permission<TKey>?> FindAsync(
        ResourceReference<TKey> resource,
        string principal,
        string privilege,
        CancellationToken cancellationToken);

    Task<PagedCollection<Permission<TKey>>> ListAsync(
        ResourceReference<TKey> resource,
        string? principal,
        PageOptions options,
        CancellationToken cancellationToken);
}
