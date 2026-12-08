using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DeliveryDestinationApi;

/// <summary>
/// The inputs of the DescribeDeliveryDestinations operation.
/// </summary>
public sealed record DescribeDeliveryDestinationsOperationRequest
{
    public required XAmzTargetDescribeDeliveryDestinations XAmzTarget { get; init; }
}
