namespace Velake.Stores;

public class Permission<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey WorkspaceId { get; set; } = default!;

    public string ResourceType { get; set; } = default!;

    public TKey ResourceId { get; set; } = default!;

    public string Principal { get; set; } = default!;

    public string Privilege { get; set; } = default!;

    public string? Grantor { get; set; }

    public DateTimeOffset GrantedAt { get; set; } = DateTimeOffset.UtcNow;
}
