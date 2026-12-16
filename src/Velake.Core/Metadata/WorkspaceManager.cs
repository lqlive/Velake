using Velake.Core.Authorization;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class WorkspaceManager<TKey>(
    string actor,
    IWorkspaceStore<TKey> workspaces,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public async Task CreateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actor);
        ArgumentException.ThrowIfNullOrWhiteSpace(workspace.Name);
        workspace.Owner = actor;
        workspace.CreatedBy = actor;
        workspace.CreatedAt = DateTimeOffset.UtcNow;
        await workspaces.CreateAsync(workspace, cancellationToken);

        var resource = new ResourceReference<TKey>(workspace.Id, nameof(Workspace<TKey>), workspace.Id);
        try
        {
            await relations.CreateAsync(resource, new Relation.Principal("owners", actor), cancellationToken);
        }
        catch
        {
            await workspaces.DeleteAsync(workspace, CancellationToken.None);
            throw;
        }
    }
}
