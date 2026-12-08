using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationApi;

/// <summary>
/// The inputs of the DeleteDeliveryDestination operation.
/// </summary>
public sealed record DeleteDeliveryDestinationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDeliveryDestinationApi XAmzTarget { get; init; }
}
