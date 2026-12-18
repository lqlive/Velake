using Velake.Stores;

namespace Velake.Contracts;

public sealed record PermissionResponse(
    Guid Id,
    Guid WorkspaceId,
    string ResourceType,
    Guid ResourceId,
    string Principal,
    string Privilege,
    string? Grantor,
    DateTimeOffset GrantedAt)
{
    internal static PermissionResponse From(Permission<Guid> permission) =>
        new(permission.Id, permission.WorkspaceId, permission.ResourceType, permission.ResourceId,
            permission.Principal, permission.Privilege, permission.Grantor, permission.GrantedAt);
}
