namespace Velake.Stores;

public class Property<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public string Name { get; set; } = default!;

    public string ResourceType { get; set; } = default!;

    public TKey ResourceId { get; set; } = default!;

    public string Value { get; set; } = default!;
}
