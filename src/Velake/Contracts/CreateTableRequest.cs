using System.Text.Json.Serialization;
using Velake.Stores;

namespace Velake.Contracts;

public sealed record CreateTableRequest(
    string Name,
    string TableType,
    IReadOnlyList<CreateColumnRequest>? Columns = null,
    string? DataSourceFormat = null,
    string? ExternalStorageLocation = null,
    string? ViewDefinition = null,
    string? Comment = null)
{
    internal Table<Guid> ToTable() => new()
    {
        Name = Name,
        TableType = TableType,
        DataSourceFormat = DataSourceFormat,
        StorageLocation = TableType == "EXTERNAL" ? ExternalStorageLocation : null,
        ViewDefinition = ViewDefinition,
        Comment = Comment,
        Columns = Columns?
            .Select((column, index) => column.ToColumn(index))
            .ToList() ?? []
    };
}

[method: JsonConstructor]
public readonly record struct CreateColumnRequest(
    string Name,
    string TypeName,
    string? TypeText = null,
    string? TypeJson = null,
    bool Nullable = true,
    int? PartitionIndex = null,
    string? Comment = null)
{
    internal Column<Guid> ToColumn(int position) => new()
    {
        Name = Name,
        OrdinalPosition = position,
        TypeName = TypeName,
        TypeText = TypeText ?? TypeName,
        TypeJson = TypeJson,
        Nullable = Nullable,
        PartitionIndex = PartitionIndex,
        Comment = Comment
    };
}
