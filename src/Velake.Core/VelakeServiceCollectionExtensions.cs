using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Velake.Core.Authorization;
using Velake.Core.Metadata;

namespace Velake.Core;

public static class VelakeServiceCollectionExtensions
{
    public static VelakeBuilder<TKey> AddVelake<TKey>(this IServiceCollection services)
        where TKey : IEquatable<TKey>
    {
        services.TryAddScoped<AuthorizationFilter<TKey>>();
        services.TryAddScoped<WorkspaceManager<TKey>>();
        services.TryAddScoped<CatalogManager<TKey>>();
        services.TryAddScoped<SchemaManager<TKey>>();
        services.TryAddScoped<TableManager<TKey>>();

        return new VelakeBuilder<TKey>(services);
    }
}
