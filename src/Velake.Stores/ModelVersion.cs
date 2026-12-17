namespace Velake.Stores;

public class ModelVersion<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey RegisteredModelId { get; set; } = default!;

    public long Version { get; set; }

    public string Source { get; set; } = default!;

    public string? StorageLocation { get; set; }

    public string Status { get; set; } = default!;

    public string? Comment { get; set; }

    public string? Owner { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public string? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
