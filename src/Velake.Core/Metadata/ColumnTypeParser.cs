using System.Text.Json;
using System.Text.RegularExpressions;
using Velake.Core.Metadata.Types;

namespace Velake.Core.Metadata;

/// <summary>Reads the catalog's TypeName, TypeText and TypeJson column representation.</summary>
internal static partial class ColumnTypeParser
{
    public static DataType Parse(string typeName, string? typeText = null, string? typeJson = null)
    {
        var name = typeName.Trim().ToUpperInvariant();
        return name switch
        {
            "BOOLEAN" => DataType.Boolean,
            "INT" or "INTEGER" => DataType.Int,
            "BIGINT" or "LONG" => DataType.Long,
            "FLOAT" => DataType.Float,
            "DOUBLE" => DataType.Double,
            "STRING" => DataType.String,
            "BINARY" => DataType.Binary,
            "DATE" => DataType.Date,
            "TIME" => DataType.Time,
            "TIMESTAMP" or "TIMESTAMP_NTZ" => DataType.Timestamp,
            "TIMESTAMPTZ" => DataType.TimestampTz,
            "UUID" => DataType.Uuid,
            "DECIMAL" => ParseDecimal(typeText),
            "ARRAY" or "MAP" or "STRUCT" => ParseNested(name, typeJson),
            _ when name.StartsWith("DECIMAL", StringComparison.Ordinal) => ParseDecimal(name),
            _ => throw new ArgumentException($"Unsupported column type '{typeName}'.", nameof(typeName))
        };
    }

    [GeneratedRegex(@"^\s*DECIMAL\s*\(\s*(?<precision>[0-9]+)\s*,\s*(?<scale>[0-9]+)\s*\)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DecimalPattern();

    private static DecimalType ParseDecimal(string? typeText)
    {
        var match = DecimalPattern().Match(typeText ?? string.Empty);
        if (!uint.TryParse(match.Groups["precision"].ValueSpan, out var precision) ||
            !uint.TryParse(match.Groups["scale"].ValueSpan, out var scale))
        {
            throw new ArgumentException("Expected DECIMAL(precision, scale).", nameof(typeText));
        }

        return new DecimalType(precision, scale);
    }

    private static DataType ParseNested(string name, string? typeJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeJson);
        try
        {
            using var document = JsonDocument.Parse(typeJson);
            var root = document.RootElement;
            if (!name.Equals(root.GetProperty("type").GetString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"Expected type '{name}'.", nameof(typeJson));
            }

            return ReadObject(name, root);
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ArgumentException($"Invalid {name} type definition.", nameof(typeJson), error);
        }
    }

    private static DataType ReadType(JsonElement type) =>
        type.ValueKind == JsonValueKind.String
            ? Parse(type.GetString()!)
            : ReadObject(type.GetProperty("type").GetString()?.ToUpperInvariant(), type);

    private static DataType ReadObject(string? name, JsonElement type) => name switch
    {
        "ARRAY" => new ArrayType(
            ReadType(type.GetProperty("elementType")),
            type.GetProperty("containsNull").GetBoolean()),
        "MAP" => new DictionaryType(
            ReadType(type.GetProperty("keyType")),
            ReadType(type.GetProperty("valueType")),
            type.GetProperty("valueContainsNull").GetBoolean()),
        "STRUCT" => new StructType(type.GetProperty("fields").EnumerateArray().Select(ReadField).ToArray()),
        _ => throw new ArgumentException($"Unsupported nested type '{name}'.", nameof(type))
    };

    private static StructField ReadField(JsonElement field) =>
        new(field.GetProperty("name").GetString() ?? throw new JsonException("Missing field name."),
            ReadType(field.GetProperty("type")),
            field.GetProperty("nullable").GetBoolean());
}
