using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Alarms;

/// <summary>
/// The inputs of the DescribeAlarms operation.
/// </summary>
public sealed record DescribeAlarmsRequest
{
    public required XAmzTargetDescribeAlarms XAmzTarget { get; init; }
}
