using Microsoft.EntityFrameworkCore;
using Velake.Core.Authorization;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.EntityFrameworkCore;

public class PermissionStore<TKey>(VelakeDbContext<TKey> context) : IPermissionStore<TKey>
    where TKey : IEquatable<TKey>
{
    public Task CreateAsync(Permission<TKey> permission, CancellationToken cancellationToken)
    {
        context.Permissions.Add(permission);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Permission<TKey> permission, CancellationToken cancellationToken)
    {
        context.Permissions.Remove(permission);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Permission<TKey>?> FindAsync(
        ResourceReference<TKey> resource,
        string principal,
        string privilege,
        CancellationToken cancellationToken) =>
        GetPermissions(resource, principal)
            .SingleOrDefaultAsync(p => p.Privilege == privilege, cancellationToken);

    public Task<PagedCollection<Permission<TKey>>> ListAsync(
        ResourceReference<TKey> resource,
        string? principal,
        PageOptions options,
        CancellationToken cancellationToken) =>
        GetPermissions(resource, principal)
            .AsNoTracking()
            .OrderBy(p => p.Principal)
            .ThenBy(p => p.Privilege)
            .ToPageAsync(options, cancellationToken);

    private IQueryable<Permission<TKey>> GetPermissions(ResourceReference<TKey> resource, string? principal)
    {
        var query = context.Permissions
            .Where(p => p.WorkspaceId.Equals(resource.WorkspaceId))
            .Where(p => p.ResourceType == resource.ResourceType)
            .Where(p => p.ResourceId.Equals(resource.ResourceId));

        if (principal is not null)
        {
            query = query.Where(p => p.Principal == principal);
        }

        return query;
    }
}
