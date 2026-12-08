using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the GetMetricData2 operation.
/// </summary>
public sealed record GetMetricData2Request
{
    public required XAmzTargetGetMetricData XAmzTarget { get; init; }
}
