namespace Velake.Iceberg;

public sealed class IcebergOptions
{
    public Uri Endpoint { get; set; } = new("http://127.0.0.1:50061");
}
