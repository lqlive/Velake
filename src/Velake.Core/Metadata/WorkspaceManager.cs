using Velake.Core.Authorization;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class WorkspaceManager<TKey>(
    ICurrentUser currentUser,
    IWorkspaceStore<TKey> workspaces,
    IAuthorizationService<TKey> authorization,
    AuthorizationFilter<TKey> filter,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public async Task CreateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(workspace.Name);
        workspace.Owner = userId;
        workspace.CreatedBy = userId;
        await workspaces.CreateAsync(workspace, cancellationToken);

        var resource = ToResource(workspace);
        try
        {
            await relations.CreateAsync(resource, new Relation.Principal("owners", userId), cancellationToken);
        }
        catch
        {
            await workspaces.DeleteAsync(workspace, CancellationToken.None);
            throw;
        }
    }

    public async Task<Workspace<TKey>?> FindByIdAsync(TKey workspaceId, CancellationToken cancellationToken)
    {
        var workspace = await workspaces.FindByIdAsync(workspaceId, cancellationToken);
        if (workspace is null)
        {
            return null;
        }

        var resource = ToResource(workspace);
        var allowed = await authorization.AuthorizeAsync(
            currentUser.Id, resource, Privilege.UseWorkspace, cancellationToken);
        return allowed ? workspace : null;
    }

    public async Task<PagedCollection<Workspace<TKey>>> ListAsync(PageOptions options, CancellationToken cancellationToken)
    {
        var page = await workspaces.ListAsync(options, cancellationToken);
        return await filter.FilterAsync(page, Privilege.UseWorkspace, ToResource, cancellationToken);
    }

    private static ResourceReference<TKey> ToResource(Workspace<TKey> workspace) =>
        new(workspace.Id, nameof(Workspace<TKey>), workspace.Id);
}
