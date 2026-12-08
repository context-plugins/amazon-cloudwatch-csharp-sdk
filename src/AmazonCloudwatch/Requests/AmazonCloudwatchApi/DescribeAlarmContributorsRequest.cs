using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the DescribeAlarmContributors operation.
/// </summary>
public sealed record DescribeAlarmContributorsRequest
{
    public required XAmzTargetDescribeAlarmContributors XAmzTarget { get; init; }
}
