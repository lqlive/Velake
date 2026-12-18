using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.Client.Configuration;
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
        _readChannel = CreateChannel(options.ReadEndpoint, new MethodName { Service = CheckService.Descriptor.FullName });
        _writeChannel = CreateChannel(options.WriteEndpoint, new MethodName
        {
            Service = WriteService.Descriptor.FullName,
            Method = nameof(WriteService.WriteServiceClient.TransactRelationTuples)
        });

        Check = new CheckService.CheckServiceClient(_readChannel);
        Read = new ReadService.ReadServiceClient(_readChannel);
        Write = new WriteService.WriteServiceClient(_writeChannel);
    }

    private static GrpcChannel CreateChannel(Uri endpoint, MethodName method)
    {
        // Retry explicit transaction conflicts only. A transport failure can leave the write outcome unknown.
        var config = new MethodConfig
        {
            Names = { method },
            RetryPolicy = new RetryPolicy
            {
                MaxAttempts = 2,
                InitialBackoff = TimeSpan.FromMilliseconds(50),
                MaxBackoff = TimeSpan.FromMilliseconds(50),
                BackoffMultiplier = 1,
                RetryableStatusCodes = { StatusCode.Aborted }
            }
        };

        return GrpcChannel.ForAddress(endpoint, new GrpcChannelOptions
        {
            ThrowOperationCanceledOnCancellation = true,
            ServiceConfig = new ServiceConfig { MethodConfigs = { config } }
        });
    }

    public void Dispose()
    {
        _readChannel.Dispose();
        _writeChannel.Dispose();
    }
}
