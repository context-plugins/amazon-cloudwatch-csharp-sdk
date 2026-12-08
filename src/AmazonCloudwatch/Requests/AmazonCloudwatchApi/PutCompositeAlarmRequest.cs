using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the PutCompositeAlarm operation.
/// </summary>
public sealed record PutCompositeAlarmRequest
{
    public required XAmzTargetPutCompositeAlarm XAmzTarget { get; init; }
}
