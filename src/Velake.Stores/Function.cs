namespace Velake.Stores;

public class Function<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey SchemaId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string Language { get; set; } = default!;

    public string Definition { get; set; } = default!;

    public string ReturnType { get; set; } = default!;

    public bool IsDeterministic { get; set; }

    public string? Comment { get; set; }

    public string? Owner { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public string? UpdatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
