using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryApi;

/// <summary>
/// The inputs of the GetDelivery operation.
/// </summary>
public sealed record GetDeliveryOperationRequest
{
    public required XAmzTargetGetDelivery XAmzTarget { get; init; }
}
