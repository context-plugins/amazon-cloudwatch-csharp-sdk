using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Alarms;

/// <summary>
/// The inputs of the DescribeAlarmsForMetric operation.
/// </summary>
public sealed record DescribeAlarmsForMetricRequest
{
    public required XAmzTargetDescribeAlarmsForMetric XAmzTarget { get; init; }
}
