namespace Velake.Stores;

public class Table<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey SchemaId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string TableType { get; set; } = default!;

    public string? DataSourceFormat { get; set; }

    public string? StorageLocation { get; set; }

    public string? ViewDefinition { get; set; }

    public List<Column<TKey>> Columns { get; set; } = [];

    public string? Comment { get; set; }

    public string? Owner { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public string? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
