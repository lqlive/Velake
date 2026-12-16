namespace Velake.Stores;

internal static class EntityId
{
    public static TKey Create<TKey>() where TKey : IEquatable<TKey> =>
        typeof(TKey) == typeof(Guid) ? (TKey)(object)Guid.CreateVersion7() : default!;
}
