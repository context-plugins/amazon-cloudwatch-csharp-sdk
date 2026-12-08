using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the GetMetricStatistics2 operation.
/// </summary>
public sealed record GetMetricStatistics2Request
{
    public required XAmzTargetGetMetricStatistics XAmzTarget { get; init; }
}
