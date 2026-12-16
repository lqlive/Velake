using Ory.Keto.RelationTuples.v1alpha2;
using Velake.Core.Authorization;

namespace Velake.Keto;

/// <summary>Maps globally unique resource IDs to Keto objects.</summary>
internal sealed class KetoResource
{
    private readonly string _namespace;
    private readonly string _object;

    private KetoResource(string resourceType, string resourceId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceType);
        _namespace = resourceType;
        _object = resourceId;
    }

    public static KetoResource From<TKey>(ResourceReference<TKey> resource) where TKey : IEquatable<TKey>
    {
        ArgumentNullException.ThrowIfNull(resource);
        return new KetoResource(resource.ResourceType, resource.GetResourceIdString());
    }

    public RelationQuery Query(string? relationName)
    {
        var query = new RelationQuery { Namespace = _namespace, Object = _object };
        if (relationName is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(relationName);
            query.Relation = relationName;
        }

        return query;
    }

    public RelationTuple ToTuple(Relation relation)
    {
        ArgumentNullException.ThrowIfNull(relation);
        ArgumentException.ThrowIfNullOrWhiteSpace(relation.Name);
        var subject = new Subject();
        switch (relation)
        {
            case Relation.Principal principal:
                ArgumentException.ThrowIfNullOrWhiteSpace(principal.PrincipalId);
                subject.Id = principal.PrincipalId;
                break;
            case Relation.Resource resource:
                ArgumentException.ThrowIfNullOrWhiteSpace(resource.ResourceType);
                ArgumentException.ThrowIfNullOrWhiteSpace(resource.ResourceId);
                subject.Set = new SubjectSet
                {
                    Namespace = resource.ResourceType,
                    Object = resource.ResourceId,
                    Relation = resource.SubjectRelation ?? string.Empty
                };
                break;
            default:
                throw new ArgumentException("Unsupported relation subject.", nameof(relation));
        }

        return new RelationTuple
        {
            Namespace = _namespace,
            Object = _object,
            Relation = relation.Name,
            Subject = subject
        };
    }

    public Relation FromTuple(RelationTuple tuple)
    {
        if (tuple.Namespace != _namespace || tuple.Object != _object)
        {
            throw new InvalidDataException("Keto returned a relation outside the requested resource.");
        }

        if (tuple.Subject?.RefCase == Subject.RefOneofCase.Id)
        {
            return new Relation.Principal(tuple.Relation, tuple.Subject.Id);
        }

        var set = tuple.Subject?.Set ?? throw new InvalidDataException("Missing Keto relation subject.");
        var subjectRelation = set.Relation.Length == 0 ? null : set.Relation;
        return new Relation.Resource(tuple.Relation, set.Namespace, set.Object, subjectRelation);
    }
}
