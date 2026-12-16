using Velake.Core.Authorization;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class CatalogManager<TKey>(
    string actor,
    ICatalogStore<TKey> catalogs,
    IAuthorizationService<TKey> authorization,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public async Task CreateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actor);
        ArgumentException.ThrowIfNullOrWhiteSpace(catalog.Name);
        var workspace = new ResourceReference<TKey>(catalog.WorkspaceId, nameof(Workspace<TKey>), catalog.WorkspaceId);
        if (!await authorization.AuthorizeAsync(actor, workspace, Privilege.CreateCatalog, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        catalog.Owner = actor;
        catalog.CreatedBy = actor;
        catalog.CreatedAt = DateTimeOffset.UtcNow;
        await catalogs.CreateAsync(catalog, cancellationToken);

        var resource = new ResourceReference<TKey>(workspace.WorkspaceId, nameof(Catalog<TKey>), catalog.Id);
        try
        {
            await relations.CreateAsync(resource,
            [
                new Relation.Resource("parents", workspace.ResourceType, workspace.ToIdString()),
                new Relation.Principal("owners", actor)
            ], cancellationToken);
        }
        catch
        {
            await catalogs.DeleteAsync(catalog, CancellationToken.None);
            throw;
        }
    }
}
