using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SubscriptionFilterApi;

/// <summary>
/// The inputs of the DeleteSubscriptionFilter operation.
/// </summary>
public sealed record DeleteSubscriptionFilterOperationRequest
{
    public required XAmzTargetAmazonCloudWatchSubscriptionFilterApi XAmzTarget { get; init; }
}
