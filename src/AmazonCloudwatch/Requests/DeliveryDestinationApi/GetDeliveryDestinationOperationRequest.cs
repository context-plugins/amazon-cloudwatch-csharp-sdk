using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationApi;

/// <summary>
/// The inputs of the GetDeliveryDestination operation.
/// </summary>
public sealed record GetDeliveryDestinationOperationRequest
{
    public required XAmzTargetGetDeliveryDestination XAmzTarget { get; init; }
}
