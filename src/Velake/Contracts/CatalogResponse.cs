using Velake.Stores;

namespace Velake.Contracts;

public sealed record CatalogResponse(
    Guid Id,
    Guid WorkspaceId,
    string Name,
    string? Comment,
    string? StorageRoot,
    string? StorageLocation,
    string? Owner,
    string? CreatedBy,
    DateTimeOffset CreatedAt,
    string? UpdatedBy,
    DateTimeOffset? UpdatedAt)
{
    internal static CatalogResponse From(Catalog<Guid> catalog) =>
        new(catalog.Id, catalog.WorkspaceId, catalog.Name, catalog.Comment, catalog.StorageRoot, catalog.StorageLocation,
            catalog.Owner, catalog.CreatedBy, catalog.CreatedAt, catalog.UpdatedBy, catalog.UpdatedAt);
}
