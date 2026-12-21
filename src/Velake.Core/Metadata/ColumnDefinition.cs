using Velake.Core.Metadata.Types;
using Velake.Stores;

namespace Velake.Core.Metadata;

public sealed record ColumnDefinition(
    string Name,
    DataType DataType,
    bool Nullable = true,
    int? PartitionIndex = null,
    string? Comment = null)
{
    public static ColumnDefinition From<TKey>(Column<TKey> column) where TKey : IEquatable<TKey> =>
        new(column.Name, ColumnTypeParser.Parse(column.TypeName, column.TypeText, column.TypeJson),
            column.Nullable, column.PartitionIndex, column.Comment);
}
