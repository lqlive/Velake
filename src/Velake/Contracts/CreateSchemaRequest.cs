namespace Velake.Contracts;

public sealed record CreateSchemaRequest(string Name, string? Comment = null, string? StorageRoot = null);
