using Ory.Keto.RelationTuples.v1alpha2;
using Velake.Core.Authorization;
using Velake.Core.Pagination;
using DeltaAction = Ory.Keto.RelationTuples.v1alpha2.RelationTupleDelta.Types.Action;

namespace Velake.Keto;

public sealed class KetoRelationStore<TKey>(KetoClient client) : IRelationStore<TKey>
    where TKey : IEquatable<TKey>
{
    public async Task CreateAsync(
        ResourceReference<TKey> resource,
        Relation relation,
        CancellationToken cancellationToken)
    {
        var target = KetoResource.From(resource);
        var tuple = target.ToTuple(relation);
        // Only a direct tuple counts here. An inherited permission can coexist with a direct grant.
        var query = target.Query(tuple.Relation);
        query.Subject = tuple.Subject;
        var request = new ListRelationTuplesRequest { RelationQuery = query, PageSize = 1 };

        using var response = client.Read.ListRelationTuplesAsync(request, client.CreateCallOptions(cancellationToken));
        var result = await response.ResponseAsync;
        if (result.RelationTuples.Count == 0)
        {
            await ApplyAsync(tuple, DeltaAction.Insert, cancellationToken);
        }
    }

    public Task DeleteAsync(
        ResourceReference<TKey> resource,
        Relation relation,
        CancellationToken cancellationToken)
    {
        var tuple = KetoResource.From(resource).ToTuple(relation);
        return ApplyAsync(tuple, DeltaAction.Delete, cancellationToken);
    }

    public async Task<PagedCollection<Relation>> ListAsync(
        ResourceReference<TKey> resource,
        string? relationName,
        PageOptions options,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentOutOfRangeException.ThrowIfNegative(options.PageSize);
        var target = KetoResource.From(resource);
        var request = new ListRelationTuplesRequest
        {
            RelationQuery = target.Query(relationName),
            PageSize = options.PageSize == 0 ? 50 : Math.Min(options.PageSize, 1000),
            PageToken = options.PageToken ?? string.Empty
        };

        using var response = client.Read.ListRelationTuplesAsync(request, client.CreateCallOptions(cancellationToken));
        var result = await response.ResponseAsync;
        return new PagedCollection<Relation>(
            result.RelationTuples.Select(target.FromTuple).ToArray(),
            result.NextPageToken.Length == 0 ? null : result.NextPageToken);
    }

    private async Task ApplyAsync(RelationTuple tuple, DeltaAction action, CancellationToken cancellationToken)
    {
        var request = new TransactRelationTuplesRequest
        {
            RelationTupleDeltas = { new RelationTupleDelta { Action = action, RelationTuple = tuple } }
        };

        using var response = client.Write.TransactRelationTuplesAsync(request, client.CreateCallOptions(cancellationToken));
        await response.ResponseAsync;
    }
}
