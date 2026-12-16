namespace Velake.Stores;

public class Column<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey TableId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public int OrdinalPosition { get; set; }

    public string TypeName { get; set; } = default!;

    public string TypeText { get; set; } = default!;

    public string? TypeJson { get; set; }

    public bool Nullable { get; set; }

    public int? PartitionIndex { get; set; }

    public string? Comment { get; set; }
}
