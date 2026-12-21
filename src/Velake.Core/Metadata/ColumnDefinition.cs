using Velake.Core.Metadata.Types;

namespace Velake.Core.Metadata;

public sealed record ColumnDefinition(
    string Name,
    DataType DataType,
    bool Nullable = true,
    int? PartitionIndex = null,
    string? Comment = null);
