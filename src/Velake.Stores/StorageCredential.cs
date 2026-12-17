namespace Velake.Stores;

public class StorageCredential<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey WorkspaceId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string Provider { get; set; } = default!;

    public string CredentialReference { get; set; } = default!;

    public bool ReadOnly { get; set; }

    public string? Comment { get; set; }

    public string? Owner { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public string? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
