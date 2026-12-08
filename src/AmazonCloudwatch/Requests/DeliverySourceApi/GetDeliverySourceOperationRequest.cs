using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliverySourceApi;

/// <summary>
/// The inputs of the GetDeliverySource operation.
/// </summary>
public sealed record GetDeliverySourceOperationRequest
{
    public required XAmzTargetGetDeliverySource XAmzTarget { get; init; }
}
