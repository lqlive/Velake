import { Context, Namespace, SubjectSet } from "@ory/keto-namespace-types"

class User implements Namespace {}

class Group implements Namespace {
  related: {
    members: User[]
  }
}

// Callers should check uppercase permissions only. The camelCase helpers omit some checks.
// Workspace membership and administration do not grant access to catalog data.
class Workspace implements Namespace {
  related: {
    grantUseWorkspace: (User | SubjectSet<Group, "members">)[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    MANAGE: (ctx: Context) =>
      this.related.owners.includes(ctx.subject) || this.related.grantManage.includes(ctx.subject),

    USE_WORKSPACE: (ctx: Context) =>
      this.related.grantUseWorkspace.includes(ctx.subject) || this.permits.MANAGE(ctx),
  }
}

class Metastore implements Namespace {
  related: {
    parents: Workspace[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantCreateCatalog: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantManage.includes(ctx.subject),

    CREATE_CATALOG: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantCreateCatalog.includes(ctx.subject),
  }
}

// Catalog → Schema → data objects. The caller must link each child to one
// verified parent in the same workspace. Keto traverses every stored parent.
class Catalog implements Namespace {
  related: {
    parents: Workspace[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantUseCatalog: (User | SubjectSet<Group, "members">)[]
    grantUseSchema: (User | SubjectSet<Group, "members">)[]
    grantCreateSchema: (User | SubjectSet<Group, "members">)[]
    grantCreateTable: (User | SubjectSet<Group, "members">)[]
    grantSelect: (User | SubjectSet<Group, "members">)[]
    grantModify: (User | SubjectSet<Group, "members">)[]
    grantReadVolume: (User | SubjectSet<Group, "members">)[]
    grantWriteVolume: (User | SubjectSet<Group, "members">)[]
    grantExecute: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    // Only explicit grants are inherited by schemas and their children.
    hasUseSchemaGrant: (ctx: Context) => this.related.grantUseSchema.includes(ctx.subject),
    hasCreateTableGrant: (ctx: Context) => this.related.grantCreateTable.includes(ctx.subject),
    hasSelectGrant: (ctx: Context) => this.related.grantSelect.includes(ctx.subject),
    hasModifyGrant: (ctx: Context) => this.related.grantModify.includes(ctx.subject),
    hasReadVolumeGrant: (ctx: Context) => this.related.grantReadVolume.includes(ctx.subject),
    hasWriteVolumeGrant: (ctx: Context) => this.related.grantWriteVolume.includes(ctx.subject),
    hasExecuteGrant: (ctx: Context) => this.related.grantExecute.includes(ctx.subject),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantManage.includes(ctx.subject),

    USE_CATALOG: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantUseCatalog.includes(ctx.subject),

    CREATE_SCHEMA: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      (this.permits.USE_CATALOG(ctx) && this.related.grantCreateSchema.includes(ctx.subject)),
  }
}

class Schema implements Namespace {
  related: {
    parents: Catalog[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantUseSchema: (User | SubjectSet<Group, "members">)[]
    grantCreateTable: (User | SubjectSet<Group, "members">)[]
    grantSelect: (User | SubjectSet<Group, "members">)[]
    grantModify: (User | SubjectSet<Group, "members">)[]
    grantReadVolume: (User | SubjectSet<Group, "members">)[]
    grantWriteVolume: (User | SubjectSet<Group, "members">)[]
    grantExecute: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    canUseCatalog: (ctx: Context) =>
      this.related.parents.traverse(catalog => catalog.permits.USE_CATALOG(ctx)),

    hasUseSchemaGrant: (ctx: Context) =>
      this.related.grantUseSchema.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasUseSchemaGrant(ctx)),

    hasCreateTableGrant: (ctx: Context) =>
      this.related.grantCreateTable.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasCreateTableGrant(ctx)),

    hasSelectGrant: (ctx: Context) =>
      this.related.grantSelect.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasSelectGrant(ctx)),

    hasModifyGrant: (ctx: Context) =>
      this.related.grantModify.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasModifyGrant(ctx)),

    hasReadVolumeGrant: (ctx: Context) =>
      this.related.grantReadVolume.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasReadVolumeGrant(ctx)),

    hasWriteVolumeGrant: (ctx: Context) =>
      this.related.grantWriteVolume.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasWriteVolumeGrant(ctx)),

    hasExecuteGrant: (ctx: Context) =>
      this.related.grantExecute.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.hasExecuteGrant(ctx)),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      this.related.grantManage.includes(ctx.subject) ||
      this.related.parents.traverse(catalog => catalog.permits.MANAGE(ctx)),

    USE_SCHEMA: (ctx: Context) =>
      this.permits.canUseCatalog(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasUseSchemaGrant(ctx)),

    CREATE_TABLE: (ctx: Context) =>
      this.permits.USE_SCHEMA(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasCreateTableGrant(ctx)),
  }
}

class Table implements Namespace {
  related: {
    parents: Schema[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantSelect: (User | SubjectSet<Group, "members">)[]
    grantModify: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    canUseSchema: (ctx: Context) =>
      this.related.parents.traverse(schema => schema.permits.USE_SCHEMA(ctx)),

    hasSelectGrant: (ctx: Context) =>
      this.related.grantSelect.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasSelectGrant(ctx)),

    hasModifyGrant: (ctx: Context) =>
      this.related.grantModify.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasModifyGrant(ctx)),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      this.related.grantManage.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.MANAGE(ctx)),

    SELECT: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasSelectGrant(ctx)),

    MODIFY: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasModifyGrant(ctx)),
  }
}

class Volume implements Namespace {
  related: {
    parents: Schema[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantReadVolume: (User | SubjectSet<Group, "members">)[]
    grantWriteVolume: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    canUseSchema: (ctx: Context) =>
      this.related.parents.traverse(schema => schema.permits.USE_SCHEMA(ctx)),

    hasReadVolumeGrant: (ctx: Context) =>
      this.related.grantReadVolume.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasReadVolumeGrant(ctx)),

    hasWriteVolumeGrant: (ctx: Context) =>
      this.related.grantWriteVolume.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasWriteVolumeGrant(ctx)),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      this.related.grantManage.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.MANAGE(ctx)),

    READ_VOLUME: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasReadVolumeGrant(ctx)),

    WRITE_VOLUME: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasWriteVolumeGrant(ctx)),
  }
}

class Function implements Namespace {
  related: {
    parents: Schema[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantExecute: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    canUseSchema: (ctx: Context) =>
      this.related.parents.traverse(schema => schema.permits.USE_SCHEMA(ctx)),

    hasExecuteGrant: (ctx: Context) =>
      this.related.grantExecute.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasExecuteGrant(ctx)),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      this.related.grantManage.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.MANAGE(ctx)),

    EXECUTE: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasExecuteGrant(ctx)),
  }
}

class RegisteredModel implements Namespace {
  related: {
    parents: Schema[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantExecute: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    canUseSchema: (ctx: Context) =>
      this.related.parents.traverse(schema => schema.permits.USE_SCHEMA(ctx)),

    hasExecuteGrant: (ctx: Context) =>
      this.related.grantExecute.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.hasExecuteGrant(ctx)),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) ||
      this.related.grantManage.includes(ctx.subject) ||
      this.related.parents.traverse(schema => schema.permits.MANAGE(ctx)),

    EXECUTE: (ctx: Context) =>
      this.permits.canUseSchema(ctx) &&
      (this.permits.isOwner(ctx) || this.permits.hasExecuteGrant(ctx)),
  }
}

// Storage permissions are independent of catalog grants and workspace membership.
class StorageCredential implements Namespace {
  related: {
    parents: Workspace[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantCreateExternalLocation: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantManage.includes(ctx.subject),

    CREATE_EXTERNAL_LOCATION: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantCreateExternalLocation.includes(ctx.subject),
  }
}

class ExternalLocation implements Namespace {
  related: {
    parents: Workspace[]
    owners: (User | SubjectSet<Group, "members">)[]
    grantManage: (User | SubjectSet<Group, "members">)[]
    grantReadFiles: (User | SubjectSet<Group, "members">)[]
    grantWriteFiles: (User | SubjectSet<Group, "members">)[]
    grantCreateExternalTable: (User | SubjectSet<Group, "members">)[]
  }

  permits = {
    isOwner: (ctx: Context) => this.related.owners.includes(ctx.subject),

    MANAGE: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantManage.includes(ctx.subject),

    READ_FILES: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantReadFiles.includes(ctx.subject),

    WRITE_FILES: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantWriteFiles.includes(ctx.subject),

    CREATE_EXTERNAL_TABLE: (ctx: Context) =>
      this.permits.isOwner(ctx) || this.related.grantCreateExternalTable.includes(ctx.subject),
  }
}
