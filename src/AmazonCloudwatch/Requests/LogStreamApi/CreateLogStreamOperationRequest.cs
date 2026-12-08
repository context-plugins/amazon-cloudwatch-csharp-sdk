using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogStreamApi;

/// <summary>
/// The inputs of the CreateLogStream operation.
/// </summary>
public sealed record CreateLogStreamOperationRequest
{
    public required XAmzTargetAmazonCloudWatchLogStreamApi XAmzTarget { get; init; }
}
