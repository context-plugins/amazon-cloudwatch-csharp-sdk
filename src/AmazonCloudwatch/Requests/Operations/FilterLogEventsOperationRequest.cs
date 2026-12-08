using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the FilterLogEvents operation.
/// </summary>
public sealed record FilterLogEventsOperationRequest
{
    public required XAmzTargetAmazonCloudWatchOperationsApi XAmzTarget { get; init; }
}
