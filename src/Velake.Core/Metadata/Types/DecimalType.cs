namespace Velake.Core.Metadata.Types;

public sealed record DecimalType(uint Precision, uint Scale) : DataType;
