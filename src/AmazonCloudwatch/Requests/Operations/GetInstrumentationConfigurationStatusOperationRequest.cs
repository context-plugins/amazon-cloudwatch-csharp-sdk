using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetInstrumentationConfigurationStatus operation.
/// </summary>
public sealed record GetInstrumentationConfigurationStatusOperationRequest
{
    public GetInstrumentationConfigurationStatusRequest? Body { get; init; }
}
