using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationPolicy;

/// <summary>
/// The inputs of the GetDeliveryDestinationPolicy operation.
/// </summary>
public sealed record GetDeliveryDestinationPolicyOperationRequest
{
    public required XAmzTargetGetDeliveryDestinationPolicy XAmzTarget { get; init; }
}
