using Velake.Core.Authorization;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class CatalogManager<TKey>(
    ICurrentUser currentUser,
    ICatalogStore<TKey> catalogs,
    IAuthorizationService<TKey> authorization,
    AuthorizationFilter<TKey> filter,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public async Task CreateAsync(Catalog<TKey> catalog, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalog.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(currentUser.Id);
        var userId = currentUser.Id;
        var workspace = new ResourceReference<TKey>(catalog.WorkspaceId, nameof(Workspace<TKey>), catalog.WorkspaceId);
        if (!await authorization.AuthorizeAsync(userId, workspace, Privilege.CreateCatalog, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        catalog.Owner = userId;
        catalog.CreatedBy = userId;
        await catalogs.CreateAsync(catalog, cancellationToken);

        var resource = ToResource(catalog);
        try
        {
            await relations.CreateAsync(resource,
            [
                new Relation.Resource("parents", workspace.ResourceType, workspace.ToIdString()),
                new Relation.Principal("owners", userId)
            ], cancellationToken);
        }
        catch
        {
            await catalogs.DeleteAsync(catalog, CancellationToken.None);
            throw;
        }
    }

    public async Task<Catalog<TKey>?> FindByNameAsync(TKey workspaceId, string name, CancellationToken cancellationToken)
    {
        var catalog = await catalogs.FindByNameAsync(workspaceId, name, cancellationToken);
        if (catalog is null)
        {
            return null;
        }

        var resource = ToResource(catalog);
        var allowed = await authorization.AuthorizeAsync(
            currentUser.Id, resource, Privilege.UseCatalog, cancellationToken);
        return allowed ? catalog : null;
    }

    public async Task<PagedCollection<Catalog<TKey>>> ListAsync(
        TKey workspaceId, PageOptions options, CancellationToken cancellationToken)
    {
        var page = await catalogs.ListAsync(workspaceId, options, cancellationToken);
        return await filter.FilterAsync(page, Privilege.UseCatalog, ToResource, cancellationToken);
    }

    private static ResourceReference<TKey> ToResource(Catalog<TKey> catalog) =>
        new(catalog.WorkspaceId, nameof(Catalog<TKey>), catalog.Id);
}
