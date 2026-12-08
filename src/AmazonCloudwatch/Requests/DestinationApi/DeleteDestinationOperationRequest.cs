using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DestinationApi;

/// <summary>
/// The inputs of the DeleteDestination operation.
/// </summary>
public sealed record DeleteDestinationOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDestinationApi XAmzTarget { get; init; }
}
