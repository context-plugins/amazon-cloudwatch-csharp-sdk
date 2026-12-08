using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDeliveryConfiguration operation.
/// </summary>
public sealed record UpdateDeliveryConfigurationOperationRequest
{
    public required XAmzTargetUpdateDeliveryConfiguration XAmzTarget { get; init; }
}
