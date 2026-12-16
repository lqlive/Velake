using Ory.Keto.RelationTuples.v1alpha2;
using Velake.Core.Authorization;

namespace Velake.Keto;

public sealed class KetoAuthorizationService<TKey>(KetoClient client) : IAuthorizationService<TKey>
    where TKey : IEquatable<TKey>
{
    public async Task<bool> AuthorizeAsync(
        string principal,
        ResourceReference<TKey> resource,
        Privilege privilege,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(privilege);
        var request = new CheckRequest
        {
            Tuple = CheckTuple(resource, principal, privilege)
        };

        using var response = client.Check.CheckAsync(request, cancellationToken: cancellationToken);
        var result = await response.ResponseAsync;
        return result.Allowed;
    }

    public async Task<IReadOnlyList<ResourceReference<TKey>>> AuthorizeManyAsync(
        string principal,
        IReadOnlyList<ResourceReference<TKey>> resources,
        Privilege privilege,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(principal);
        ArgumentNullException.ThrowIfNull(privilege);
        ArgumentNullException.ThrowIfNull(resources);
        cancellationToken.ThrowIfCancellationRequested();

        var authorized = new List<ResourceReference<TKey>>();
        foreach (var batch in resources.Chunk(client.BatchSize))
        {
            var request = new BatchCheckRequest();
            foreach (var resource in batch)
            {
                request.Tuples.Add(CheckTuple(resource, principal, privilege));
            }

            using var response = client.Check.BatchCheckAsync(request, cancellationToken: cancellationToken);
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

    private static RelationTuple CheckTuple(ResourceReference<TKey> resource, string principal, Privilege privilege)
    {
        ArgumentNullException.ThrowIfNull(resource);
        if (!privilege.CanCheckOn(resource.ResourceType))
        {
            throw new ArgumentException($"Cannot check {privilege.Name} on {resource.ResourceType}.", nameof(privilege));
        }

        return KetoResource.From(resource).ToTuple(new Relation.Principal(privilege.Name, principal));
    }
}
