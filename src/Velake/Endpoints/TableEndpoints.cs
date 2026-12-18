using Microsoft.AspNetCore.Http.Features;
using Velake.Contracts;
using Velake.Core.Authorization;
using Velake.Core.Metadata;
using Velake.Core.Pagination;
using Velake.Extensions;
using Velake.Stores;

namespace Velake.Endpoints;

internal static class TableEndpoints
{
    private const string GetTableRoute = "GetTable";

    internal static void MapTableEndpoints(this RouteGroupBuilder schemas)
    {
        var group = schemas.MapGroup("/{schemaName}/tables");
        group.AddEndpointFilter(LookupSchemaAsync);
        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);

        var table = group.MapGroup("/{name}");
        table.MapGet("/", GetAsync).WithName(GetTableRoute);
        table.MapPermissionRoutes(LookupResourceAsync);
    }

    private static async ValueTask<object?> LookupSchemaAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var catalog = http.Features.GetRequiredFeature<Catalog<Guid>>();
        var schemaName = (string)http.Request.RouteValues["schemaName"]!;
        var schemas = http.RequestServices.GetRequiredService<ISchemaStore<Guid>>();
        var schema = await schemas.FindByNameAsync(catalog.Id, schemaName, http.RequestAborted);
        if (schema is null)
        {
            return Results.NotFound();
        }

        http.Features.Set(schema);
        return await next(context);
    }

    private static async Task<ResourceReference<Guid>?> LookupResourceAsync(HttpContext context)
    {
        // MANAGE can be granted independently of SELECT.
        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var schema = context.Features.GetRequiredFeature<Schema<Guid>>();
        var name = (string)context.Request.RouteValues["name"]!;
        var tables = context.RequestServices.GetRequiredService<ITableStore<Guid>>();
        var table = await tables.FindByNameAsync(schema.Id, name, context.RequestAborted);
        return table is null ? null : new(catalog.WorkspaceId, nameof(Table<Guid>), table.Id);
    }

    private static async Task<IResult> CreateAsync(
        HttpContext context, CreateTableRequest request, TableManager<Guid> manager, CancellationToken cancellationToken)
    {
        var catalog = context.Features.GetRequiredFeature<Catalog<Guid>>();
        var schema = context.Features.GetRequiredFeature<Schema<Guid>>();
        var table = request.ToTable();
        try
        {
            if (!await manager.CreateAsync(catalog.WorkspaceId, schema.Id, table, cancellationToken))
            {
                return Results.Conflict("A table with this name already exists in the schema.");
            }
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Forbid();
        }
        catch (ArgumentException error)
        {
            return Results.BadRequest(error.Message);
        }

        return Results.CreatedAtRoute(GetTableRoute,
            new { catalog.WorkspaceId, catalogName = catalog.Name, schemaName = schema.Name, table.Name },
            TableResponse.From(table));
    }

    private static async Task<IResult> GetAsync(
        HttpContext context, Guid workspaceId, string name, TableManager<Guid> manager, CancellationToken cancellationToken)
    {
        var schema = context.Features.GetRequiredFeature<Schema<Guid>>();
        var table = await manager.FindByNameAsync(workspaceId, schema.Id, name, cancellationToken);
        return table is null ? Results.NotFound() : Results.Ok(TableResponse.From(table));
    }

    private static async Task<IResult> ListAsync(
        HttpContext context, Guid workspaceId, [AsParameters] PageOptions options,
        TableManager<Guid> manager, CancellationToken cancellationToken)
    {
        if (options.PageSize < 0)
        {
            return Results.BadRequest("Page size cannot be negative.");
        }

        var schema = context.Features.GetRequiredFeature<Schema<Guid>>();
        var page = await manager.ListAsync(workspaceId, schema.Id, options, cancellationToken);
        return Results.Ok(new PagedCollection<TableResponse>(
            page.Items.Select(TableResponse.From).ToArray(), page.NextPageToken));
    }
}
