using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Velake.Core;
using Velake.Core.Metadata;

namespace Velake.EntityFrameworkCore;

public static class VelakeEntityFrameworkBuilderExtensions
{
    public static VelakeBuilder<TKey> AddEntityFrameworkStores<TKey>(
        this VelakeBuilder<TKey> builder,
        Action<DbContextOptionsBuilder>? configure = null) where TKey : IEquatable<TKey>
    {
        builder.Services.AddDbContext<VelakeDbContext<TKey>>(configure);
        builder.Services.TryAddScoped<IWorkspaceStore<TKey>, WorkspaceStore<TKey>>();
        builder.Services.TryAddScoped<ICatalogStore<TKey>, CatalogStore<TKey>>();
        builder.Services.TryAddScoped<ISchemaStore<TKey>, SchemaStore<TKey>>();
        builder.Services.TryAddScoped<ITableStore<TKey>, TableStore<TKey>>();
        return builder.AddPermissionStore<PermissionStore<TKey>>();
    }
}
