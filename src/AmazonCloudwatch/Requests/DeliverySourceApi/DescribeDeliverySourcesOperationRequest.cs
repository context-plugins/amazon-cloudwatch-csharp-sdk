using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliverySourceApi;

/// <summary>
/// The inputs of the DescribeDeliverySources operation.
/// </summary>
public sealed record DescribeDeliverySourcesOperationRequest
{
    public required XAmzTargetDescribeDeliverySources XAmzTarget { get; init; }
}
