namespace Velake.Core.Metadata.Types;

public sealed record DictionaryType(DataType KeyType, DataType ValueType, bool ValueContainsNull = true) : DataType;
