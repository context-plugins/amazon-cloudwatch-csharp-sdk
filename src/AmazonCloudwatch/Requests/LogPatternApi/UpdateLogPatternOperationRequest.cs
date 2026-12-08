using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogPatternApi;

/// <summary>
/// The inputs of the UpdateLogPattern operation.
/// </summary>
public sealed record UpdateLogPatternOperationRequest
{
    public required XAmzTargetUpdateLogPattern XAmzTarget { get; init; }
}
