using Velake.Core.Metadata;
using Velake.Core.Metadata.Types;

namespace Velake.Iceberg;

internal static class IcebergSchemaConverter
{
    public static V1.Column ToColumn(ColumnDefinition column)
    {
        var result = new V1.Column
        {
            Name = column.Name,
            Nullable = column.Nullable,
            DataType = ToDataType(column.DataType)
        };

        if (column.PartitionIndex is int index)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            result.PartitionIndex = (uint)index;
        }

        if (column.Comment is not null)
        {
            result.Comment = column.Comment;
        }

        return result;
    }

    private static V1.DataType ToDataType(DataType type) => type switch
    {
        PrimitiveType primitive => new() { Primitive = ToPrimitive(primitive.Kind) },
        DecimalType number => new()
        {
            Decimal = new V1.DecimalType { Precision = number.Precision, Scale = number.Scale }
        },
        ArrayType array => new()
        {
            Array = new V1.ArrayType
            {
                ElementType = ToDataType(array.ElementType),
                ContainsNull = array.ContainsNull
            }
        },
        DictionaryType dictionary => new()
        {
            Map = new V1.MapType
            {
                KeyType = ToDataType(dictionary.KeyType),
                ValueType = ToDataType(dictionary.ValueType),
                ValueContainsNull = dictionary.ValueContainsNull
            }
        },
        StructType record => new() { StructType = ToStruct(record) },
        _ => throw new ArgumentException("Unsupported Iceberg column type.", nameof(type))
    };

    private static V1.StructType ToStruct(StructType type)
    {
        var result = new V1.StructType();
        foreach (var field in type.Fields)
        {
            result.Fields.Add(new V1.StructField
            {
                Name = field.Name,
                DataType = ToDataType(field.DataType),
                Nullable = field.Nullable
            });
        }

        return result;
    }

    private static V1.PrimitiveType ToPrimitive(PrimitiveKind kind) => kind switch
    {
        PrimitiveKind.Boolean => V1.PrimitiveType.Boolean,
        PrimitiveKind.Int => V1.PrimitiveType.Int,
        PrimitiveKind.Long => V1.PrimitiveType.Long,
        PrimitiveKind.Float => V1.PrimitiveType.Float,
        PrimitiveKind.Double => V1.PrimitiveType.Double,
        PrimitiveKind.String => V1.PrimitiveType.String,
        PrimitiveKind.Binary => V1.PrimitiveType.Binary,
        PrimitiveKind.Date => V1.PrimitiveType.Date,
        PrimitiveKind.Time => V1.PrimitiveType.Time,
        PrimitiveKind.Timestamp => V1.PrimitiveType.Timestamp,
        PrimitiveKind.TimestampTz => V1.PrimitiveType.Timestamptz,
        PrimitiveKind.Uuid => V1.PrimitiveType.Uuid,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
