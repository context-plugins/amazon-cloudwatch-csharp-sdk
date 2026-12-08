using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogPatternApi;

/// <summary>
/// The inputs of the CreateLogPattern operation.
/// </summary>
public sealed record CreateLogPatternOperationRequest
{
    public required XAmzTargetAmazonCloudWatchLogPatternApi XAmzTarget { get; init; }
}
