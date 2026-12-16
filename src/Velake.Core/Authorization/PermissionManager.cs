using Velake.Core.Pagination;

namespace Velake.Core.Authorization;

/// <summary>
/// Operates in the caller's authorized workspace. Resource references must come from
/// trusted metadata lookups, including the subject of a resource-to-resource relation.
/// </summary>
public class PermissionManager<TKey>(
    TKey workspaceId,
    IAuthorizationService<TKey> authorization,
    IRelationStore<TKey> relations) where TKey : IEquatable<TKey>
{
    public Task<bool> AuthorizeAsync(
        string principal,
        ResourceReference<TKey> resource,
        string action,
        CancellationToken cancellationToken)
    {
        EnsureWorkspace(resource);
        return authorization.AuthorizeAsync(principal, resource, action, cancellationToken);
    }

    public Task<IReadOnlyList<ResourceReference<TKey>>> AuthorizeManyAsync(
        string principal,
        IReadOnlyList<ResourceReference<TKey>> resources,
        string action,
        CancellationToken cancellationToken)
    {
        // Later batches must use the same references that were checked here.
        var snapshot = resources.ToArray();
        foreach (var resource in snapshot)
        {
            EnsureWorkspace(resource);
        }

        return authorization.AuthorizeManyAsync(principal, snapshot, action, cancellationToken);
    }

    public Task CreateRelationAsync(
        ResourceReference<TKey> resource,
        Relation.Principal principal,
        CancellationToken cancellationToken)
    {
        EnsureWorkspace(resource);
        return relations.CreateAsync(resource, principal, cancellationToken);
    }

    public Task CreateRelationAsync(
        ResourceReference<TKey> resource,
        string name,
        ResourceReference<TKey> subject,
        string? subjectRelation,
        CancellationToken cancellationToken)
    {
        var relation = ResourceRelation(resource, name, subject, subjectRelation);
        return relations.CreateAsync(resource, relation, cancellationToken);
    }

    public Task DeleteRelationAsync(
        ResourceReference<TKey> resource,
        Relation.Principal principal,
        CancellationToken cancellationToken)
    {
        EnsureWorkspace(resource);
        return relations.DeleteAsync(resource, principal, cancellationToken);
    }

    public Task DeleteRelationAsync(
        ResourceReference<TKey> resource,
        string name,
        ResourceReference<TKey> subject,
        string? subjectRelation,
        CancellationToken cancellationToken)
    {
        var relation = ResourceRelation(resource, name, subject, subjectRelation);
        return relations.DeleteAsync(resource, relation, cancellationToken);
    }

    public Task<PagedCollection<Relation>> ListRelationsAsync(
        ResourceReference<TKey> resource,
        string? relationName,
        PageOptions options,
        CancellationToken cancellationToken)
    {
        EnsureWorkspace(resource);
        return relations.ListAsync(resource, relationName, options, cancellationToken);
    }

    private Relation.Resource ResourceRelation(
        ResourceReference<TKey> resource,
        string name,
        ResourceReference<TKey> subject,
        string? subjectRelation)
    {
        EnsureWorkspace(resource);
        EnsureWorkspace(subject);
        return new Relation.Resource(name, subject.ResourceType, subject.GetResourceIdString(), subjectRelation);
    }

    private void EnsureWorkspace(ResourceReference<TKey> resource)
    {
        if (!workspaceId.Equals(resource.WorkspaceId) ||
            (resource.ResourceType == "Workspace" && !workspaceId.Equals(resource.ResourceId)))
        {
            throw new UnauthorizedAccessException("The resource belongs to another workspace.");
        }
    }
}
