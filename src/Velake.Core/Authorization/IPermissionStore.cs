using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Authorization;

public interface IPermissionStore<TKey> where TKey : IEquatable<TKey>
{
    Task<Permission<TKey>> GrantAsync(
        ResourceReference<TKey> resource,
        string principal,
        string privilege,
        string grantor,
        CancellationToken cancellationToken);

    Task RevokeAsync(
        ResourceReference<TKey> resource,
        string principal,
        string privilege,
        CancellationToken cancellationToken);

    /// <summary>
    /// Lists direct grants on the resource, optionally filtered by principal.
    /// </summary>
    Task<PagedCollection<Permission<TKey>>> ListAsync(
        ResourceReference<TKey> resource,
        string? principal,
        PageOptions options,
        CancellationToken cancellationToken);
}
