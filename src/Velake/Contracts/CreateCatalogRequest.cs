namespace Velake.Contracts;

public sealed record CreateCatalogRequest(string Name, string? Comment = null, string? StorageRoot = null);
