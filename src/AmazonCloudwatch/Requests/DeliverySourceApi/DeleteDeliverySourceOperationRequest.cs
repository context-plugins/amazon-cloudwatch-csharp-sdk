using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliverySourceApi;

/// <summary>
/// The inputs of the DeleteDeliverySource operation.
/// </summary>
public sealed record DeleteDeliverySourceOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDeliverySourceApi XAmzTarget { get; init; }
}
