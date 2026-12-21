namespace Velake.Core.Metadata.Types;

public sealed record PrimitiveType(PrimitiveKind Kind) : DataType;

public enum PrimitiveKind
{
    Boolean,
    Int,
    Long,
    Float,
    Double,
    String,
    Binary,
    Date,
    Time,
    Timestamp,
    TimestampTz,
    Uuid
}
