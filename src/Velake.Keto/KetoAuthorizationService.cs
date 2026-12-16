using Ory.Keto.RelationTuples.v1alpha2;
using Velake.Core.Authorization;

namespace Velake.Keto;

public sealed class KetoAuthorizationService<TKey>(KetoClient client) : IAuthorizationService<TKey>
    where TKey : IEquatable<TKey>
{
    public async Task<bool> AuthorizeAsync(
        string principal,
        ResourceReference<TKey> resource,
        string action,
        CancellationToken cancellationToken)
    {
        var request = new CheckRequest
        {
            Tuple = KetoResource.From(resource).ToTuple(new Relation.Principal(action, principal))
        };

        using var response = client.Check.CheckAsync(request, client.CreateCallOptions(cancellationToken));
        var result = await response.ResponseAsync;
        return result.Allowed;
    }

    public async Task<IReadOnlyList<ResourceReference<TKey>>> AuthorizeManyAsync(
        string principal,
        IReadOnlyList<ResourceReference<TKey>> resources,
        string action,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(principal);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentNullException.ThrowIfNull(resources);
        cancellationToken.ThrowIfCancellationRequested();

        var authorized = new List<ResourceReference<TKey>>();
        var relation = new Relation.Principal(action, principal);
        foreach (var batch in resources.Chunk(client.BatchSize))
        {
            var request = new BatchCheckRequest();
            foreach (var resource in batch)
            {
                request.Tuples.Add(KetoResource.From(resource).ToTuple(relation));
            }

            using var response = client.Check.BatchCheckAsync(request, client.CreateCallOptions(cancellationToken));
            var result = await response.ResponseAsync;
            if (result.Results.Count != batch.Length)
            {
                throw new InvalidDataException("Keto returned an unexpected number of authorization decisions.");
            }

            // Keto returns decisions in request order, including duplicate resources.
            foreach (var (resource, decision) in batch.Zip(result.Results))
            {
                if (decision.Error.Length != 0)
                {
                    throw new InvalidOperationException($"Keto could not evaluate a permission: {decision.Error}");
                }

                if (decision.Allowed)
                {
                    authorized.Add(resource);
                }
            }
        }

        return authorized;
    }
}
