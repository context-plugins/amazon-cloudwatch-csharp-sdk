using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryApi;

/// <summary>
/// The inputs of the CreateDelivery operation.
/// </summary>
public sealed record CreateDeliveryOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDeliveryApi XAmzTarget { get; init; }
}
