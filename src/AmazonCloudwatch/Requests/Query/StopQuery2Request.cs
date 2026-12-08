using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Query;

/// <summary>
/// The inputs of the StopQuery2 operation.
/// </summary>
public sealed record StopQuery2Request
{
    public required XAmzTargetStopQuery XAmzTarget { get; init; }
}
