using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the SetAlarmState operation.
/// </summary>
public sealed record SetAlarmStateRequest
{
    public required XAmzTargetSetAlarmState XAmzTarget { get; init; }
}
