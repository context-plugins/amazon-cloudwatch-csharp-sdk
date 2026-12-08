using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the DescribeAlarmHistory operation.
/// </summary>
public sealed record DescribeAlarmHistoryRequest
{
    public required XAmzTargetDescribeAlarmHistory XAmzTarget { get; init; }
}
