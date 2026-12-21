namespace Velake.Core.Metadata.Types;

public sealed record ArrayType(DataType ElementType, bool ContainsNull = true) : DataType;
