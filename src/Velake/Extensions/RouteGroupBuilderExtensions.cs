using Microsoft.AspNetCore.Http.Features;
using Velake.Contracts;
using Velake.Core;
using Velake.Core.Authorization;
using Velake.Core.Pagination;

namespace Velake.Extensions;

internal static class RouteGroupBuilderExtensions
{
    internal static void MapPermissionRoutes(
        this RouteGroupBuilder group, Func<HttpContext, Task<ResourceReference<Guid>?>> resolveResource)
    {
        var permissions = group.MapGroup("/permissions");
        permissions.AddEndpointFilter(async (context, next) =>
        {
            var http = context.HttpContext;
            var resource = await resolveResource(http);
            if (resource is null)
            {
                return Results.NotFound();
            }

            var currentUser = http.RequestServices.GetRequiredService<ICurrentUser>();
            var authorization = http.RequestServices.GetRequiredService<IAuthorizationService<Guid>>();
            var allowed = await authorization.AuthorizeAsync(
                currentUser.Id, resource, Privilege.Manage, http.RequestAborted);
            if (!allowed)
            {
                return Results.Forbid();
            }

            http.Features.Set(resource);
            return await next(context);
        });

        permissions.MapGet("/", ListAsync);
        permissions.MapPost("/", GrantAsync);
        permissions.MapDelete("/", RevokeAsync);
    }

    private static async Task<IResult> ListAsync(
        HttpContext context, string? principal, [AsParameters] PageOptions options,
        PermissionManager<Guid> manager, CancellationToken cancellationToken)
    {
        if (options.PageSize < 0)
        {
            return Results.BadRequest("Page size cannot be negative.");
        }

        var resource = context.Features.GetRequiredFeature<ResourceReference<Guid>>();
        var page = await manager.ListAsync(resource, principal, options, cancellationToken);
        return Results.Ok(new PagedCollection<PermissionResponse>(
            page.Items.Select(PermissionResponse.From).ToArray(), page.NextPageToken));
    }

    private static Task<IResult> GrantAsync(
        HttpContext context, PermissionRequest request, PermissionManager<Guid> manager, CancellationToken cancellationToken) =>
        ApplyAsync(context, request, manager, revoke: false, cancellationToken);

    private static Task<IResult> RevokeAsync(
        HttpContext context, [AsParameters] PermissionRequest request,
        PermissionManager<Guid> manager, CancellationToken cancellationToken) =>
        ApplyAsync(context, request, manager, revoke: true, cancellationToken);

    private static async Task<IResult> ApplyAsync(
        HttpContext context, PermissionRequest request, PermissionManager<Guid> manager,
        bool revoke, CancellationToken cancellationToken)
    {
        var resource = context.Features.GetRequiredFeature<ResourceReference<Guid>>();
        if (string.IsNullOrWhiteSpace(request.Principal))
        {
            return Results.BadRequest("A principal is required.");
        }

        if (!Privilege.TryParse(request.Privilege, out var privilege) || !privilege.CanGrantOn(resource.ResourceType))
        {
            return Results.BadRequest($"Invalid privilege for {resource.ResourceType}.");
        }

        if (revoke)
        {
            await manager.RevokeAsync(resource, request.Principal, privilege, cancellationToken);
            return Results.NoContent();
        }

        var permission = await manager.GrantAsync(resource, request.Principal, privilege, cancellationToken);
        return Results.Ok(PermissionResponse.From(permission));
    }
}
