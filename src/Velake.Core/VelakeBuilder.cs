using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Velake.Core.Authorization;

namespace Velake.Core;

public sealed class VelakeBuilder<TKey>(IServiceCollection services) where TKey : IEquatable<TKey>
{
    public IServiceCollection Services { get; } = services;

    public VelakeBuilder<TKey> AddPermissionStore<TStore>() where TStore : class, IPermissionStore<TKey>
    {
        Services.TryAddScoped<IPermissionStore<TKey>, TStore>();
        Services.TryAddScoped<PermissionManager<TKey>>();

        return this;
    }
}
