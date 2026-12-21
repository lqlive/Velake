namespace Velake.Core.Metadata;

public sealed record TableMetadata(
    string StorageLocation,
    string MetadataLocation,
    string MetadataJson);
