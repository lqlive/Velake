using Velake.Stores;

namespace Velake.Core.Metadata;

public interface ITableMetadataService<TKey> where TKey : IEquatable<TKey>
{
    /// <summary>Writes initial metadata in the table's assigned storage directory for the catalog to publish.</summary>
    Task<TableMetadata> CreateAsync(Table<TKey> table, CancellationToken cancellationToken);

    /// <summary>Writes initial metadata using the columns in declaration order.</summary>
    Task<TableMetadata> CreateAsync(
        TKey tableId, string storageLocation, IEnumerable<ColumnDefinition> columns, CancellationToken cancellationToken);

    /// <summary>Reads the exact metadata file selected by the catalog.</summary>
    Task<TableMetadata> GetAsync(Table<TKey> table, string metadataLocation, CancellationToken cancellationToken);
}
