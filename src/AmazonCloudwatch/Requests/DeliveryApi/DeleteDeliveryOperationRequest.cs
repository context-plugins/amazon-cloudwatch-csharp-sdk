using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryApi;

/// <summary>
/// The inputs of the DeleteDelivery operation.
/// </summary>
public sealed record DeleteDeliveryOperationRequest
{
    public required XAmzTargetDeleteDelivery XAmzTarget { get; init; }
}
