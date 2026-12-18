using Velake.Stores;

namespace Velake.Contracts;

public sealed record TableResponse(
    Guid Id,
    Guid SchemaId,
    string Name,
    string TableType,
    string? DataSourceFormat,
    string? StorageLocation,
    string? ViewDefinition,
    IReadOnlyList<ColumnResponse> Columns,
    string? Comment,
    string? Owner,
    string? CreatedBy,
    DateTimeOffset CreatedAt,
    string? UpdatedBy,
    DateTimeOffset? UpdatedAt)
{
    internal static TableResponse From(Table<Guid> table) =>
        new(table.Id, table.SchemaId, table.Name, table.TableType, table.DataSourceFormat, table.StorageLocation,
            table.ViewDefinition, table.Columns.Select(ColumnResponse.From).ToArray(), table.Comment,
            table.Owner, table.CreatedBy, table.CreatedAt, table.UpdatedBy, table.UpdatedAt);
}
