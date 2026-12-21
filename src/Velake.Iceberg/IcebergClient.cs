using Grpc.Net.Client;
using Velake.Iceberg.V1;

namespace Velake.Iceberg;

public sealed class IcebergClient : IDisposable
{
    private readonly GrpcChannel _channel;

    internal TableMetadataService.TableMetadataServiceClient Tables { get; }

    public IcebergClient(IcebergOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _channel = GrpcChannel.ForAddress(options.Endpoint, new GrpcChannelOptions
        {
            ThrowOperationCanceledOnCancellation = true
        });
        Tables = new TableMetadataService.TableMetadataServiceClient(_channel);
    }

    public void Dispose() => _channel.Dispose();
}
