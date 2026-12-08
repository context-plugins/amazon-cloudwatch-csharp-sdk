using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StopQuery operation.
/// </summary>
public sealed record StopQueryOperationRequest
{
    public required XAmzTargetStopQuery XAmzTarget { get; init; }
}
