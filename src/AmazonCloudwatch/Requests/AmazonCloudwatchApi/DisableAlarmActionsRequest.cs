using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the DisableAlarmActions operation.
/// </summary>
public sealed record DisableAlarmActionsRequest
{
    public required XAmzTargetDisableAlarmActions XAmzTarget { get; init; }
}
