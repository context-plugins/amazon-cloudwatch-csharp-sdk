using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the PutMetricAlarm2 operation.
/// </summary>
public sealed record PutMetricAlarm2Request
{
    public required XAmzTargetPutMetricAlarm XAmzTarget { get; init; }
}
