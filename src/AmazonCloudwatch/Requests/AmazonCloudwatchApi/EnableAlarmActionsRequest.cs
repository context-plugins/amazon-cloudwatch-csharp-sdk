using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the EnableAlarmActions operation.
/// </summary>
public sealed record EnableAlarmActionsRequest
{
    public required XAmzTargetEnableAlarmActions XAmzTarget { get; init; }
}
