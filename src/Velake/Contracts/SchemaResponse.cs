using Velake.Stores;

namespace Velake.Contracts;

public sealed record SchemaResponse(
    Guid Id,
    Guid CatalogId,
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
    internal static SchemaResponse From(Schema<Guid> schema) =>
        new(schema.Id, schema.CatalogId, schema.Name, schema.Comment, schema.StorageRoot, schema.StorageLocation,
            schema.Owner, schema.CreatedBy, schema.CreatedAt, schema.UpdatedBy, schema.UpdatedAt);
}
