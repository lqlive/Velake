namespace Velake.Core.Authorization;

public interface IAuthorizationService<TKey> where TKey : IEquatable<TKey>
{
    Task<bool> AuthorizeAsync(
        string principal,
        ResourceReference<TKey> resource,
        Privilege privilege,
        CancellationToken cancellationToken);

    /// <summary>
    /// Returns the resources on which the principal can perform the action, in input order.
    /// </summary>
    Task<IReadOnlyList<ResourceReference<TKey>>> AuthorizeManyAsync(
        string principal,
        IReadOnlyList<ResourceReference<TKey>> resources,
        Privilege privilege,
        CancellationToken cancellationToken);
}
