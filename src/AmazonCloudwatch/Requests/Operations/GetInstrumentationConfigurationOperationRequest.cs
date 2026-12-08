using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetInstrumentationConfiguration operation.
/// </summary>
public sealed record GetInstrumentationConfigurationOperationRequest
{
    public GetInstrumentationConfigurationRequest? Body { get; init; }
}
