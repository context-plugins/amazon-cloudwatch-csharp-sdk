using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationApi;

/// <summary>
/// The inputs of the PutDeliveryDestination operation.
/// </summary>
public sealed record PutDeliveryDestinationOperationRequest
{
    public required XAmzTargetPutDeliveryDestination XAmzTarget { get; init; }
}
