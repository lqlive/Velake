using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Authorization;

public interface IPermissionStore<TKey> where TKey : IEquatable<TKey>
{
    /// <summary>
    /// Creates a direct grant or returns the existing record for the same resource,
    /// principal and privilege. A retry preserves the original grantor and grant time.
    /// </summary>
    Task<Permission<TKey>> GrantAsync(
        ResourceReference<TKey> resource,
        string principal,
        string privilege,
        string grantor,
        CancellationToken cancellationToken);

    /// <summary>Removes a direct grant. An absent grant is already revoked.</summary>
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
