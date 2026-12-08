using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationPolicy;

/// <summary>
/// The inputs of the DeleteDeliveryDestinationPolicy operation.
/// </summary>
public sealed record DeleteDeliveryDestinationPolicyOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi XAmzTarget { get; init; }
}
