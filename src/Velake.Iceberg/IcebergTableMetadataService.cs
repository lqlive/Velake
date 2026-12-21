using System.Globalization;
using Velake.Core.Metadata;
using Velake.Iceberg.V1;
using Velake.Stores;

namespace Velake.Iceberg;

public sealed class IcebergTableMetadataService<TKey>(IcebergClient client) : ITableMetadataService<TKey>
    where TKey : IEquatable<TKey>
{
    public Task<TableMetadata> CreateAsync(Table<TKey> table, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(table.StorageLocation);
        var columns = table.Columns.OrderBy(c => c.OrdinalPosition).Select(ColumnDefinition.From);
        return CreateAsync(table.Id, table.StorageLocation, columns, cancellationToken);
    }

    public async Task<TableMetadata> CreateAsync(
        TKey tableId, string storageLocation, IEnumerable<ColumnDefinition> columns, CancellationToken cancellationToken)
    {
        var request = new CreateTableRequest { Table = ToReference(tableId, storageLocation) };
        request.Columns.AddRange(columns.Select(IcebergSchemaConverter.ToColumn));

        using var response = client.Tables.CreateTableAsync(request, cancellationToken: cancellationToken);
        var result = await response.ResponseAsync;
        return ToMetadata(result);
    }

    public async Task<TableMetadata> GetAsync(
        Table<TKey> table, string metadataLocation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(table);
        var request = new GetTableMetadataRequest
        {
            Table = ToReference(table.Id, table.StorageLocation),
            MetadataLocation = metadataLocation
        };

        using var response = client.Tables.GetTableMetadataAsync(request, cancellationToken: cancellationToken);
        var result = await response.ResponseAsync;
        return ToMetadata(result);
    }

    private static TableReference ToReference(TKey tableId, string? storageLocation)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storageLocation);
        return new TableReference
        {
            TableId = Convert.ToString(tableId, CultureInfo.InvariantCulture),
            StorageLocation = storageLocation
        };
    }

    private static TableMetadata ToMetadata(TableResponse result) =>
        new(result.StorageLocation, result.MetadataLocation, result.MetadataJson);
}
