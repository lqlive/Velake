using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Velake.Core;
using Velake.Core.Metadata;

namespace Velake.Iceberg;

public static class IcebergServiceCollectionExtensions
{
    public static VelakeBuilder<TKey> AddIceberg<TKey>(
        this VelakeBuilder<TKey> builder,
        Action<IcebergOptions>? configure = null) where TKey : IEquatable<TKey>
    {
        var services = builder.Services;
        services.AddOptions<IcebergOptions>();
        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.TryAddSingleton(provider =>
            new IcebergClient(provider.GetRequiredService<IOptions<IcebergOptions>>().Value));
        services.TryAddScoped<ITableMetadataService<TKey>, IcebergTableMetadataService<TKey>>();
        return builder;
    }
}
