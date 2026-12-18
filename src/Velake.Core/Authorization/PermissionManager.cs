using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Authorization;

/// <summary>
/// Records direct grants and maintains their corresponding relations.
/// The caller must resolve resources in the authorized workspace and check MANAGE first.
/// </summary>
public class PermissionManager<TKey>(
    ICurrentUser currentUser,
    IPermissionStore<TKey> permissions,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public async Task<Permission<TKey>> GrantAsync(
        ResourceReference<TKey> resource,
        string principal,
        Privilege privilege,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(principal);
        var relation = new Relation.Principal(privilege.GetRelationName(resource.ResourceType), principal);

        var permission = await permissions.FindAsync(resource, principal, privilege.Name, cancellationToken);
        if (permission is null)
        {
            permission = new Permission<TKey>
            {
                WorkspaceId = resource.WorkspaceId,
                ResourceType = resource.ResourceType,
                ResourceId = resource.ResourceId,
                Principal = principal,
                Privilege = privilege.Name,
                Grantor = currentUser.Id
            };
            await permissions.CreateAsync(permission, cancellationToken);
        }

        // A retry must also finish a previously failed relation write.
        await relations.CreateAsync(resource, relation, cancellationToken);
        return permission;
    }

    public async Task RevokeAsync(
        ResourceReference<TKey> resource,
        string principal,
        Privilege privilege,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(principal);
        var relation = new Relation.Principal(privilege.GetRelationName(resource.ResourceType), principal);

        // Remove access first so a failed record update cannot restore a revoked grant.
        await relations.DeleteAsync(resource, relation, cancellationToken);

        var permission = await permissions.FindAsync(resource, principal, privilege.Name, cancellationToken);
        if (permission is not null)
        {
            await permissions.DeleteAsync(permission, cancellationToken);
        }
    }

    public Task<PagedCollection<Permission<TKey>>> ListAsync(
        ResourceReference<TKey> resource,
        string? principal,
        PageOptions options,
        CancellationToken cancellationToken) =>
        permissions.ListAsync(resource, principal, options, cancellationToken);
}
