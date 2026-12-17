using Velake.Core.Pagination;

namespace Velake.Core.Authorization;

public sealed class AuthorizationFilter<TKey>(
    ICurrentUser currentUser,
    IAuthorizationService<TKey> authorization) where TKey : IEquatable<TKey>
{
    /// <summary>Filters one page and preserves the store's continuation token, even for an empty result.</summary>
    public async Task<PagedCollection<T>> FilterAsync<T>(
        PagedCollection<T> page,
        Privilege privilege,
        Func<T, ResourceReference<TKey>> toResource,
        CancellationToken cancellationToken)
    {
        if (page.Items.Count == 0)
        {
            return page;
        }

        var resources = page.Items.Select(toResource).ToArray();
        var authorized = await authorization.AuthorizeManyAsync(currentUser.Id, resources, privilege, cancellationToken);
        var allowed = authorized.ToHashSet();
        var items = page.Items
            .Zip(resources, (item, resource) => (item, resource))
            .Where(x => allowed.Contains(x.resource))
            .Select(x => x.item)
            .ToArray();

        return page with { Items = items };
    }
}
