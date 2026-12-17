using Velake.Contracts;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Endpoints;

internal static class WorkspaceEndpoints
{
    private const string GetWorkspaceRoute = "GetWorkspace";

    internal static void MapWorkspaceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/workspaces")
            .RequireAuthorization();

        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);
        group.MapGet("/{workspaceId:guid}", GetAsync).WithName(GetWorkspaceRoute);
    }

    private static async Task<IResult> CreateAsync(
        CreateWorkspaceRequest request, WorkspaceManager<Guid> manager, CancellationToken cancellationToken)
    {
        var workspace = new Workspace<Guid>
        {
            Name = request.Name,
            Comment = request.Comment,
            StorageRoot = request.StorageRoot
        };

        await manager.CreateAsync(workspace, cancellationToken);
        return Results.CreatedAtRoute(GetWorkspaceRoute, new { workspaceId = workspace.Id }, WorkspaceResponse.From(workspace));
    }

    private static async Task<IResult> GetAsync(
        Guid workspaceId, WorkspaceManager<Guid> manager, CancellationToken cancellationToken)
    {
        var workspace = await manager.FindByIdAsync(workspaceId, cancellationToken);
        return workspace is null ? Results.NotFound() : Results.Ok(WorkspaceResponse.From(workspace));
    }

    private static async Task<PagedCollection<WorkspaceResponse>> ListAsync(
        [AsParameters] PageOptions options, WorkspaceManager<Guid> manager, CancellationToken cancellationToken)
    {
        var page = await manager.ListAsync(options, cancellationToken);
        return new PagedCollection<WorkspaceResponse>(page.Items.Select(WorkspaceResponse.From).ToArray(), page.NextPageToken);
    }
}
