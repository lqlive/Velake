namespace Velake.Stores;

public class Volume<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey SchemaId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string VolumeType { get; set; } = default!;

    public string StorageLocation { get; set; } = default!;

    public string? Comment { get; set; }

    public string? Owner { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public string? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
