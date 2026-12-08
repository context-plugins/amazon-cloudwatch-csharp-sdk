using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Integration;

/// <summary>
/// The inputs of the GetIntegration operation.
/// </summary>
public sealed record GetIntegrationOperationRequest
{
    public required XAmzTargetGetIntegration XAmzTarget { get; init; }
}
