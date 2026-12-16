# Velake.Keto

This adapter uses the [Ory Keto v26.2.0 gRPC definitions](https://github.com/ory/keto/tree/v26.2.0/proto/ory/keto/relation_tuples/v1alpha2).
The four upstream files and their [license](Protos/ory/keto/LICENSE) are in `Protos/ory/keto`.
The build generates internal C# clients. Keep the upstream import paths intact when upgrading.

## Calling Keto

Reuse one `KetoClient` per deployment and dispose it at shutdown. The defaults are
`http://localhost:4466` for checks and reads and `http://localhost:4467` for writes.
Set `BatchSize` to the server's batch limit or lower. It defaults to 10.
The adapter sets no gRPC deadline. Pass the caller's `CancellationToken` to cancel pending requests.

```csharp
using Velake.Core.Authorization;
using Velake.Keto;
using Velake.Stores;

// Example metadata. In production, resolve both resources in the authorized workspace.
var workspace = new Workspace<Guid> { Name = "Finance" };
var catalog = new Catalog<Guid> { WorkspaceId = workspace.Id, Name = "Sales" };
var group = new ResourceReference<Guid>(workspace.Id, "Group", Guid.CreateVersion7());
var sales = new ResourceReference<Guid>(catalog.WorkspaceId, "Catalog", catalog.Id);
var parent = new ResourceReference<Guid>(workspace.Id, "Workspace", workspace.Id);

var ct = CancellationToken.None;
using var client = new KetoClient(new KetoOptions());
var permissions = new PermissionManager<Guid>(
    workspace.Id, new KetoAuthorizationService<Guid>(client), new KetoRelationStore<Guid>(client));

await permissions.CreateRelationAsync(sales, "parents", parent, null, ct);
await permissions.CreateRelationAsync(group, new Relation.Principal("members", "alice"), ct);
await permissions.CreateRelationAsync(sales, "readers", group, "members", ct);
var allowed = await permissions.AuthorizeAsync("alice", sales, "readers", ct);
await permissions.DeleteRelationAsync(sales, "readers", group, "members", ct);
```

## Mapping

- The resource type is the Keto namespace. Both the object and any referenced resource use their globally unique IDs directly. New entities with a `Guid` key generate UUIDv7 by default. Other key types must supply stable, globally unique values. Use the same representation for the object's entire lifetime.
- The workspace scope belongs to Core. Resolve references from trusted metadata, using workspace-scoped lookups such as `ICatalogStore.FindByIdAsync(workspaceId, catalogId, ct)`. For a schema or table, resolve its workspace through the parent chain. Never copy an unverified workspace ID from a request into a resource reference.
- `PermissionManager` compares the authorized workspace with the resolved target and any related resource before calling Keto. The low-level adapters do not look up ownership. Authorize the caller separately before modifying relationships.
- A principal is a globally unique ID from the authentication system. Use explicit `parents` relationships for the workspace, catalog, schema and table hierarchy. Inheritance requires an explicit OPL rule.
- `ListAsync` returns direct relationships. Pass a null relation name to list all names, and reuse the page token with the same resource and filter. `AuthorizeManyAsync` preserves input order and duplicates. A failed check raises an error instead of returning partial results.
- Creation checks for an existing direct tuple before insertion. Concurrent writers still need coordination for uniqueness. Grantor and grant time belong to the separate `IPermissionStore` audit records.

## Existing deployments

Before switching clients, rebuild any previously prefixed Keto tuples from authoritative metadata.
Map both object IDs and resource subjects to their global IDs, preserving principal IDs and relation names.
Verify there are no ID collisions across workspaces. The adapter does not read or rewrite legacy tuples.
