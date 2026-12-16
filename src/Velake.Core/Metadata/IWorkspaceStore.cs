using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Core.Metadata;

public interface IWorkspaceStore<TKey> where TKey : IEquatable<TKey>
{
    Task CreateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken);
    Task UpdateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken);
    Task DeleteAsync(Workspace<TKey> workspace, CancellationToken cancellationToken);
    Task<Workspace<TKey>?> FindByIdAsync(TKey workspaceId, CancellationToken cancellationToken);
    Task<Workspace<TKey>?> FindByNameAsync(string name, CancellationToken cancellationToken);
    Task<PagedCollection<Workspace<TKey>>> ListAsync(PageOptions options, CancellationToken cancellationToken);
}
