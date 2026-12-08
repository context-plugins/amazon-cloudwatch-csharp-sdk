using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListInstrumentationConfigurations operation.
/// </summary>
public sealed record ListInstrumentationConfigurationsOperationRequest
{
    public ListInstrumentationConfigurationsRequest? Body { get; init; }
}
