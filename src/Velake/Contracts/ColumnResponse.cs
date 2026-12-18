using Velake.Stores;

namespace Velake.Contracts;

public sealed record ColumnResponse(
    string Name,
    int OrdinalPosition,
    string TypeName,
    string TypeText,
    string? TypeJson,
    bool Nullable,
    int? PartitionIndex,
    string? Comment)
{
    internal static ColumnResponse From(Column<Guid> column) =>
        new(column.Name, column.OrdinalPosition, column.TypeName, column.TypeText, column.TypeJson,
            column.Nullable, column.PartitionIndex, column.Comment);
}
