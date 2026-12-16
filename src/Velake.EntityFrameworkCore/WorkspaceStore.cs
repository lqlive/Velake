using Microsoft.EntityFrameworkCore;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.EntityFrameworkCore;

public class WorkspaceStore<TKey>(VelakeDbContext<TKey> context) : IWorkspaceStore<TKey>
    where TKey : IEquatable<TKey>
{
    public Task CreateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken)
    {
        context.Workspaces.Add(workspace);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Workspace<TKey> workspace, CancellationToken cancellationToken)
    {
        context.Workspaces.Update(workspace);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Workspace<TKey> workspace, CancellationToken cancellationToken)
    {
        context.Workspaces.Remove(workspace);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Workspace<TKey>?> FindByIdAsync(TKey workspaceId, CancellationToken cancellationToken) =>
        context.Workspaces.SingleOrDefaultAsync(w => w.Id.Equals(workspaceId), cancellationToken);

    public Task<Workspace<TKey>?> FindByNameAsync(string name, CancellationToken cancellationToken) =>
        context.Workspaces.SingleOrDefaultAsync(w => w.Name == name, cancellationToken);

    public Task<PagedCollection<Workspace<TKey>>> ListAsync(PageOptions options, CancellationToken cancellationToken) =>
        context.Workspaces.AsNoTracking().OrderBy(w => w.Name).ToPageAsync(options, cancellationToken);
}
