using Velake.Stores;

namespace Velake.Contracts;

public sealed record WorkspaceResponse(
    Guid Id,
    string Name,
    string? Comment,
    string? StorageRoot,
    string? Owner,
    string? CreatedBy,
    DateTimeOffset CreatedAt,
    string? UpdatedBy,
    DateTimeOffset? UpdatedAt)
{
    internal static WorkspaceResponse From(Workspace<Guid> workspace) =>
        new(workspace.Id, workspace.Name, workspace.Comment, workspace.StorageRoot,
            workspace.Owner, workspace.CreatedBy, workspace.CreatedAt, workspace.UpdatedBy, workspace.UpdatedAt);
}
