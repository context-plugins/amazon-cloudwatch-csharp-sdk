using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.SubscriptionFilterApi;

/// <summary>
/// The inputs of the PutSubscriptionFilter operation.
/// </summary>
public sealed record PutSubscriptionFilterOperationRequest
{
    public required XAmzTargetPutSubscriptionFilter XAmzTarget { get; init; }
}
