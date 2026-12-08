using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the CreateLogGroup operation.
/// </summary>
public sealed record CreateLogGroupOperationRequest
{
    public required XAmzTargetAmazonCloudWatchLogGroupApi XAmzTarget { get; init; }
}
