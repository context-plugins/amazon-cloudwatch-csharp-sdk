using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the BatchDeleteInstrumentationConfigurations operation.
/// </summary>
public sealed record BatchDeleteInstrumentationConfigurationsOperationRequest
{
    public BatchDeleteInstrumentationConfigurationsRequest? Body { get; init; }
}
