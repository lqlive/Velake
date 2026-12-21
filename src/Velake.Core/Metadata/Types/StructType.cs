namespace Velake.Core.Metadata.Types;

public sealed record StructType(IReadOnlyList<StructField> Fields) : DataType;

public sealed record StructField(string Name, DataType DataType, bool Nullable = true);
