using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateComponentConfiguration operation.
/// </summary>
public sealed record UpdateComponentConfigurationOperationRequest
{
    public required XAmzTargetUpdateComponentConfiguration XAmzTarget { get; init; }
}
