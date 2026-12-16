namespace Velake.Core.Authorization;

public abstract record Relation(string Name)
{
    public sealed record Principal(string Name, string PrincipalId) : Relation(Name);

    /// <summary>
    /// References a resource in the same workspace, or a set of its subjects
    /// when a relation such as "members" is specified.
    /// </summary>
    public sealed record Resource(
        string Name,
        string ResourceType,
        string ResourceId,
        string? SubjectRelation = null) : Relation(Name);
}
