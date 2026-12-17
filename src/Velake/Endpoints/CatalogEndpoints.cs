using Velake.Contracts;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Stores;

namespace Velake.Endpoints;

internal static class CatalogEndpoints
{
    private const string GetCatalogRoute = "GetCatalog";

    internal static void MapCatalogEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/workspaces/{workspaceId:guid}/catalogs")
            .RequireAuthorization();

        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);
        group.MapGet("/{name}", GetAsync).WithName(GetCatalogRoute);
    }

    private static async Task<IResult> CreateAsync(
        Guid workspaceId, CreateCatalogRequest request, CatalogManager<Guid> manager, CancellationToken cancellationToken)
    {
        var catalog = new Catalog<Guid>
        {
            WorkspaceId = workspaceId,
            Name = request.Name,
            Comment = request.Comment,
            StorageRoot = request.StorageRoot
        };

        await manager.CreateAsync(catalog, cancellationToken);
        return Results.CreatedAtRoute(GetCatalogRoute, new { workspaceId, catalog.Name }, CatalogResponse.From(catalog));
    }

    private static async Task<IResult> GetAsync(
        Guid workspaceId, string name, CatalogManager<Guid> manager, CancellationToken cancellationToken)
    {
        var catalog = await manager.FindByNameAsync(workspaceId, name, cancellationToken);
        return catalog is null ? Results.NotFound() : Results.Ok(CatalogResponse.From(catalog));
    }

    private static async Task<PagedCollection<CatalogResponse>> ListAsync(
        Guid workspaceId, [AsParameters] PageOptions options, CatalogManager<Guid> manager, CancellationToken cancellationToken)
    {
        var page = await manager.ListAsync(workspaceId, options, cancellationToken);
        return new PagedCollection<CatalogResponse>(page.Items.Select(CatalogResponse.From).ToArray(), page.NextPageToken);
    }
}
