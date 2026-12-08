using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Alarms;

/// <summary>
/// The inputs of the DeleteAlarms operation.
/// </summary>
public sealed record DeleteAlarmsRequest
{
    public required XAmzTargetAmazonCloudWatchAlarmsApi XAmzTarget { get; init; }
}
