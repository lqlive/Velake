# Velake.Iceberg

Velake.Iceberg implements `ITableMetadataService<TKey>` using the Rust
[gRPC service](../../rust/crates/velake/proto/iceberg.proto). Set
`Iceberg:Endpoint` to override `http://127.0.0.1:50061`.

Supply a table UUID, a directory URI under the storage root, and columns in
declaration order. Each create writes a new file for the catalog to publish.

```csharp
using Velake.Core.Metadata;
using Velake.Core.Metadata.Types;

ColumnDefinition[] columns =
[
    new("id", DataType.Long, Nullable: false),
    new("amount", new DecimalType(12, 2)),
    new("tags", new ArrayType(DataType.String))
];

var created = await metadata.CreateAsync(tableId, storageLocation, columns, cancellationToken);
```

For stored tables, `CreateAsync(table, cancellationToken)` converts the existing
`TypeName`, `TypeText`, and `TypeJson` fields in ordinal order. Use
`GetAsync(table, metadataLocation, cancellationToken)` to read a published file.
