using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryApi;

/// <summary>
/// The inputs of the DescribeDeliveries operation.
/// </summary>
public sealed record DescribeDeliveriesOperationRequest
{
    public required XAmzTargetDescribeDeliveries XAmzTarget { get; init; }
}
