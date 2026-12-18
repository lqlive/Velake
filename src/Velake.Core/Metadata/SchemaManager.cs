using Velake.Core.Authorization;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class SchemaManager<TKey>(
    ICurrentUser currentUser,
    ISchemaStore<TKey> schemas,
    IAuthorizationService<TKey> authorization,
    AuthorizationFilter<TKey> filter,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    /// <summary>Returns false if the catalog already contains a schema with this name.</summary>
    public async Task<bool> CreateAsync(Catalog<TKey> catalog, Schema<TKey> schema, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema.Name);
        var userId = currentUser.Id;
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        var parent = new ResourceReference<TKey>(catalog.WorkspaceId, nameof(Catalog<TKey>), catalog.Id);
        if (!await authorization.AuthorizeAsync(userId, parent, Privilege.CreateSchema, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        if (await schemas.FindByNameAsync(catalog.Id, schema.Name, cancellationToken) is not null)
        {
            return false;
        }

        schema.CatalogId = catalog.Id;
        schema.Owner = userId;
        schema.CreatedBy = userId;
        await schemas.CreateAsync(schema, cancellationToken);

        try
        {
            await relations.CreateAsync(ToResource(catalog, schema),
            [
                new Relation.Resource("parents", parent.ResourceType, parent.ToIdString()),
                new Relation.Principal("owners", userId)
            ], cancellationToken);
        }
        catch
        {
            await schemas.DeleteAsync(schema, CancellationToken.None);
            throw;
        }

        return true;
    }

    public async Task<Schema<TKey>?> FindByNameAsync(Catalog<TKey> catalog, string name, CancellationToken cancellationToken)
    {
        var schema = await schemas.FindByNameAsync(catalog.Id, name, cancellationToken);
        if (schema is null)
        {
            return null;
        }

        var allowed = await authorization.AuthorizeAsync(
            currentUser.Id, ToResource(catalog, schema), Privilege.UseSchema, cancellationToken);
        return allowed ? schema : null;
    }

    public async Task<PagedCollection<Schema<TKey>>> ListAsync(
        Catalog<TKey> catalog, PageOptions options, CancellationToken cancellationToken)
    {
        var page = await schemas.ListAsync(catalog.Id, options, cancellationToken);
        return await filter.FilterAsync(page, Privilege.UseSchema, schema => ToResource(catalog, schema), cancellationToken);
    }

    private static ResourceReference<TKey> ToResource(Catalog<TKey> catalog, Schema<TKey> schema) =>
        new(catalog.WorkspaceId, nameof(Schema<TKey>), schema.Id);
}
