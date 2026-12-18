using Velake.Core.Authorization;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public class TableManager<TKey>(
    ICurrentUser currentUser,
    ITableStore<TKey> tables,
    IAuthorizationService<TKey> authorization,
    AuthorizationFilter<TKey> filter,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    /// <summary>Returns false if the schema already contains a table with this name.</summary>
    public async Task<bool> CreateAsync(
        TKey workspaceId, TKey schemaId, Table<TKey> table, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var parent = new ResourceReference<TKey>(workspaceId, nameof(Schema<TKey>), schemaId);
        if (!await authorization.AuthorizeAsync(userId, parent, Privilege.CreateTable, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(table.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(table.TableType);
        if (await tables.FindByNameAsync(schemaId, table.Name, cancellationToken) is not null)
        {
            return false;
        }

        table.SchemaId = schemaId;
        table.Owner = userId;
        table.CreatedBy = userId;
        await tables.CreateAsync(table, cancellationToken);

        try
        {
            await relations.CreateAsync(ToResource(workspaceId, table),
            [
                new Relation.Resource("parents", parent.ResourceType, parent.ToIdString()),
                new Relation.Principal("owners", userId)
            ], cancellationToken);
        }
        catch
        {
            await tables.DeleteAsync(table, CancellationToken.None);
            throw;
        }

        return true;
    }

    public async Task<Table<TKey>?> FindByNameAsync(
        TKey workspaceId, TKey schemaId, string name, CancellationToken cancellationToken)
    {
        var table = await tables.FindByNameAsync(schemaId, name, cancellationToken);
        if (table is null)
        {
            return null;
        }

        var allowed = await authorization.AuthorizeAsync(
            currentUser.Id, ToResource(workspaceId, table), Privilege.Select, cancellationToken);
        return allowed ? table : null;
    }

    public async Task<PagedCollection<Table<TKey>>> ListAsync(
        TKey workspaceId, TKey schemaId, PageOptions options, CancellationToken cancellationToken)
    {
        var page = await tables.ListAsync(schemaId, options, cancellationToken);
        return await filter.FilterAsync(page, Privilege.Select, table => ToResource(workspaceId, table), cancellationToken);
    }

    private static ResourceReference<TKey> ToResource(TKey workspaceId, Table<TKey> table) =>
        new(workspaceId, nameof(Table<TKey>), table.Id);
}
