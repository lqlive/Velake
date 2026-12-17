using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Velake.Core;
using Velake.Core.Authorization;

namespace Velake.Keto;

public static class KetoServiceCollectionExtensions
{
    public static VelakeBuilder<TKey> AddKeto<TKey>(
        this VelakeBuilder<TKey> builder,
        Action<KetoOptions>? configure = null) where TKey : IEquatable<TKey>
    {
        var services = builder.Services;
        services.AddOptions<KetoOptions>();
        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.TryAddSingleton(provider => new KetoClient(provider.GetRequiredService<IOptions<KetoOptions>>().Value));
        services.TryAddScoped<IAuthorizationService<TKey>, KetoAuthorizationService<TKey>>();
        services.TryAddScoped<IRelationStore<TKey>, KetoRelationStore<TKey>>();
        return builder;
    }
}
