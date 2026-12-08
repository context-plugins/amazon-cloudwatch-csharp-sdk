using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Alarms;

/// <summary>
/// The inputs of the PutMetricAlarm operation.
/// </summary>
public sealed record PutMetricAlarmRequest
{
    public required XAmzTargetPutMetricAlarm XAmzTarget { get; init; }
}
