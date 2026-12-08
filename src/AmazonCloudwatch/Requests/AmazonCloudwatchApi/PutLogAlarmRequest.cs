using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the PutLogAlarm operation.
/// </summary>
public sealed record PutLogAlarmRequest
{
    public required XAmzTargetPutLogAlarm XAmzTarget { get; init; }
}
