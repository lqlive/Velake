namespace Velake.Contracts;

public sealed record CreateWorkspaceRequest(string Name, string? Comment = null, string? StorageRoot = null);
