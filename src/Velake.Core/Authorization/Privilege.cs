using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Velake.Core.Authorization;

/// <summary>A business permission and the resources on which it can be checked or granted.</summary>
public sealed class Privilege
{
    private const string GrantPrefix = "grant";

    // Index the declared instances for API input. No custom privileges are registered at runtime.
    private static readonly Dictionary<string, Privilege> s_knownPrivileges = new(StringComparer.Ordinal);

    public static Privilege Manage { get; } = new(nameof(Manage),
        [
            "Workspace",
            "Metastore",
            "Catalog",
            "Schema",
            "Table",
            "Volume",
            "Function",
            "RegisteredModel",
            "StorageCredential",
            "ExternalLocation"
        ]);

    public static Privilege UseWorkspace { get; } = new(nameof(UseWorkspace), ["Workspace"]);
    public static Privilege CreateCatalog { get; } = new(nameof(CreateCatalog), ["Metastore"]);
    public static Privilege UseCatalog { get; } = new(nameof(UseCatalog), ["Catalog"]);
    public static Privilege CreateSchema { get; } = new(nameof(CreateSchema), ["Catalog"]);
    public static Privilege UseSchema { get; } = new(nameof(UseSchema), ["Schema"], ["Catalog"]);
    public static Privilege CreateTable { get; } = new(nameof(CreateTable), ["Schema"], ["Catalog"]);

    public static Privilege Select { get; } = new(nameof(Select), ["Table"], ["Catalog", "Schema"]);
    public static Privilege Modify { get; } = new(nameof(Modify), ["Table"], ["Catalog", "Schema"]);
    public static Privilege ReadVolume { get; } = new(nameof(ReadVolume), ["Volume"], ["Catalog", "Schema"]);
    public static Privilege WriteVolume { get; } = new(nameof(WriteVolume), ["Volume"], ["Catalog", "Schema"]);
    public static Privilege Execute { get; } = new(nameof(Execute), ["Function", "RegisteredModel"], ["Catalog", "Schema"]);

    public static Privilege CreateExternalLocation { get; } = new(nameof(CreateExternalLocation), ["StorageCredential"]);
    public static Privilege ReadFiles { get; } = new(nameof(ReadFiles), ["ExternalLocation"]);
    public static Privilege WriteFiles { get; } = new(nameof(WriteFiles), ["ExternalLocation"]);
    public static Privilege CreateExternalTable { get; } = new(nameof(CreateExternalTable), ["ExternalLocation"]);

    private readonly string _relationName;
    private readonly string[] _targets;
    private readonly string[] _ancestors;

    private Privilege(string name, string[] targets, params string[] ancestors)
    {
        Name = JsonNamingPolicy.SnakeCaseUpper.ConvertName(name);
        _relationName = GrantPrefix + name;
        _targets = targets;
        _ancestors = ancestors;
        s_knownPrivileges.Add(Name, this);
    }

    /// <summary>The canonical name used by the API, permission records and authorization checks.</summary>
    public string Name { get; }

    /// <summary>Whether this resource defines the final permission check.</summary>
    public bool CanCheckOn(string resourceType) => _targets.Contains(resourceType);

    /// <summary>Grants can also be made on ancestors, such as SELECT on a catalog.</summary>
    public bool CanGrantOn(string resourceType) => CanCheckOn(resourceType) || _ancestors.Contains(resourceType);

    /// <summary>Returns the direct relation for a supported grant, including group grants.</summary>
    public string GetRelationName(string resourceType) =>
        CanGrantOn(resourceType)
            ? _relationName
            : throw new ArgumentException($"Cannot grant {Name} on {resourceType}.", nameof(resourceType));

    public static bool TryParse(string? name, [NotNullWhen(true)] out Privilege? privilege)
    {
        privilege = name is null ? null : s_knownPrivileges.GetValueOrDefault(name);
        return privilege is not null;
    }

    public static Privilege Parse(string name) =>
        TryParse(name, out var privilege) ? privilege : throw new FormatException($"Unknown privilege '{name}'.");

    public override string ToString() => Name;
}
