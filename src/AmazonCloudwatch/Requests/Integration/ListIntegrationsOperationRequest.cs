using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Integration;

/// <summary>
/// The inputs of the ListIntegrations operation.
/// </summary>
public sealed record ListIntegrationsOperationRequest
{
    public required XAmzTargetListIntegrations XAmzTarget { get; init; }
}
