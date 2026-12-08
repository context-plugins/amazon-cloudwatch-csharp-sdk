using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the CreateInstrumentationConfiguration operation.
/// </summary>
public sealed record CreateInstrumentationConfigurationOperationRequest
{
    public CreateInstrumentationConfigurationRequest? Body { get; init; }
}
