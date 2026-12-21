namespace Velake.Core.Metadata.Types;

public abstract record DataType
{
    public static PrimitiveType Boolean { get; } = new(PrimitiveKind.Boolean);
    public static PrimitiveType Int { get; } = new(PrimitiveKind.Int);
    public static PrimitiveType Long { get; } = new(PrimitiveKind.Long);
    public static PrimitiveType Float { get; } = new(PrimitiveKind.Float);
    public static PrimitiveType Double { get; } = new(PrimitiveKind.Double);
    public static PrimitiveType String { get; } = new(PrimitiveKind.String);
    public static PrimitiveType Binary { get; } = new(PrimitiveKind.Binary);
    public static PrimitiveType Date { get; } = new(PrimitiveKind.Date);
    public static PrimitiveType Time { get; } = new(PrimitiveKind.Time);
    public static PrimitiveType Timestamp { get; } = new(PrimitiveKind.Timestamp);
    public static PrimitiveType TimestampTz { get; } = new(PrimitiveKind.TimestampTz);
    public static PrimitiveType Uuid { get; } = new(PrimitiveKind.Uuid);
}
