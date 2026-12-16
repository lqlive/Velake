namespace Velake.Stores;

public class FunctionParameter<TKey> where TKey : IEquatable<TKey>
{
    public TKey Id { get; set; } = EntityId.Create<TKey>();

    public TKey FunctionId { get; set; } = default!;

    public string Name { get; set; } = default!;

    public int OrdinalPosition { get; set; }

    public string TypeName { get; set; } = default!;

    public string TypeText { get; set; } = default!;

    public string? TypeJson { get; set; }

    public string? DefaultValue { get; set; }

    public string? Comment { get; set; }
}
