using Grpc.Net.Client;
using Ory.Keto.RelationTuples.v1alpha2;

namespace Velake.Keto;

/// <summary>Owns the reusable read and write channels for a Keto deployment.</summary>
public sealed class KetoClient : IDisposable
{
    private readonly GrpcChannel _readChannel;
    private readonly GrpcChannel _writeChannel;

    internal CheckService.CheckServiceClient Check { get; }
    internal ReadService.ReadServiceClient Read { get; }
    internal WriteService.WriteServiceClient Write { get; }
    internal int BatchSize { get; }

    public KetoClient(KetoOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.BatchSize);

        BatchSize = options.BatchSize;
        _readChannel = CreateChannel(options.ReadEndpoint);
        _writeChannel = CreateChannel(options.WriteEndpoint);

        Check = new CheckService.CheckServiceClient(_readChannel);
        Read = new ReadService.ReadServiceClient(_readChannel);
        Write = new WriteService.WriteServiceClient(_writeChannel);
    }

    private static GrpcChannel CreateChannel(Uri endpoint) =>
        GrpcChannel.ForAddress(endpoint, new GrpcChannelOptions { ThrowOperationCanceledOnCancellation = true });

    public void Dispose()
    {
        _readChannel.Dispose();
        _writeChannel.Dispose();
    }
}
