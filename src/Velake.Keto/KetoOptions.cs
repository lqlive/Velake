namespace Velake.Keto;

public sealed class KetoOptions
{
    private const string DefaultReadEndpoint = "http://localhost:4466";
    private const string DefaultWriteEndpoint = "http://localhost:4467";
    public Uri ReadEndpoint { get; set; } = new(DefaultReadEndpoint);
    public Uri WriteEndpoint { get; set; } = new(DefaultWriteEndpoint);
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    public int BatchSize { get; set; } = 10;
}
