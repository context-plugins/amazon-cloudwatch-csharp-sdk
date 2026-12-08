using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SubscriptionFilterApi;

/// <summary>
/// The inputs of the DescribeSubscriptionFilters operation.
/// </summary>
public sealed record DescribeSubscriptionFiltersOperationRequest
{
    public required XAmzTargetDescribeSubscriptionFilters XAmzTarget { get; init; }
}
