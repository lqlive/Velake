using Microsoft.AspNetCore.Http.Features;
using Velake.Contracts;
using Velake.Core.Authorization;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Extensions;
using Velake.Stores;

namespace Velake.Endpoints;

internal static class SchemaEndpoints
{
    private const string GetSchemaRoute = "GetSchema";

    internal static void MapSchemaEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/workspaces/{workspaceId:guid}/catalogs/{catalogName}/schemas")
            .RequireAuthorization();

        group.AddEndpointFilter(LookupCatalogAsync);
        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);

        var schema = group.MapGroup("/{name}");
        schema.MapGet("/", GetAsync).WithName(GetSchemaRoute);
        schema.MapPermissionRoutes(LookupResourceAsync);

        group.MapTableEndpoints();
    }

    private static async ValueTask<object?> LookupCatalogAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var workspaceId = Guid.Parse((string)http.Request.RouteValues["workspaceId"]!);
        var catalogName = (string)http.Request.RouteValues["catalogName"]!;
        var catalogs = http.RequestServices.GetRequiredService<ICatalogStore<Guid>>();
        var catalog = await catalogs.FindByNameAsync(workspaceId, catalogName, http.RequestAborted);
        if (catalog is null)
        {
            return Results.NotFound();
        }

        http.Features.Set(catalog);
        return await next(context);
    }

    private static async Task<ResourceReference<Guid>?> LookupResourceAsync(HttpContext context)
    {
        // MANAGE is independent of the USE_SCHEMA check in SchemaManager.
        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var name = (string)context.Request.RouteValues["name"]!;
        var schemas = context.RequestServices.GetRequiredService<ISchemaStore<Guid>>();
        var schema = await schemas.FindByNameAsync(catalog.Id, name, context.RequestAborted);
        return schema is null ? null : new(catalog.WorkspaceId, nameof(Schema<Guid>), schema.Id);
    }

    private static async Task<IResult> CreateAsync(
        HttpContext context, CreateSchemaRequest request, SchemaManager<Guid> manager, CancellationToken cancellationToken)
    {
        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var schema = new Schema<Guid>
        {
            Name = request.Name,
            Comment = request.Comment,
            StorageRoot = request.StorageRoot
        };

        try
        {
            if (!await manager.CreateAsync(catalog, schema, cancellationToken))
            {
                return Results.Conflict("A schema with this name already exists in the catalog.");
            }
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Forbid();
        }

        return Results.CreatedAtRoute(GetSchemaRoute,
            new { catalog.WorkspaceId, catalogName = catalog.Name, schema.Name }, SchemaResponse.From(schema));
    }

    private static async Task<IResult> GetAsync(
        HttpContext context, string name, SchemaManager<Guid> manager, CancellationToken cancellationToken)
    {
        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var schema = await manager.FindByNameAsync(catalog, name, cancellationToken);
        return schema is null ? Results.NotFound() : Results.Ok(SchemaResponse.From(schema));
    }

    private static async Task<IResult> ListAsync(
        HttpContext context, [AsParameters] PageOptions options, SchemaManager<Guid> manager, CancellationToken cancellationToken)
    {
        if (options.PageSize < 0)
        {
            return Results.BadRequest("Page size cannot be negative.");
        }

        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var page = await manager.ListAsync(catalog, options, cancellationToken);
        return Results.Ok(new PagedCollection<SchemaResponse>(
            page.Items.Select(SchemaResponse.From).ToArray(), page.NextPageToken));
    }
}
