using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteInstrumentationConfiguration operation.
/// </summary>
public sealed record DeleteInstrumentationConfigurationOperationRequest
{
    public DeleteInstrumentationConfigurationRequest? Body { get; init; }
}
