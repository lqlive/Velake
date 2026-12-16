using System.Globalization;

namespace Velake.Core.Authorization;

/// <summary>Identifies a resource and the workspace that owns it in the metadata store.</summary>
public sealed record ResourceReference<TKey>(
    TKey WorkspaceId,
    string ResourceType,
    TKey ResourceId)
    where TKey : IEquatable<TKey>
{
    public string GetResourceIdString()
    {
        var id = Convert.ToString(ResourceId, CultureInfo.InvariantCulture);
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return id;
    }
}
