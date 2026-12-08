using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationPolicy;

/// <summary>
/// The inputs of the PutDeliveryDestinationPolicy operation.
/// </summary>
public sealed record PutDeliveryDestinationPolicyOperationRequest
{
    public required XAmzTargetPutDeliveryDestinationPolicy XAmzTarget { get; init; }
}
