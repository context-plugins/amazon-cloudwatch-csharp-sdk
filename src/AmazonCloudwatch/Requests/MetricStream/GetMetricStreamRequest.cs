using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the GetMetricStream operation.
/// </summary>
public sealed record GetMetricStreamRequest
{
    public required XAmzTargetGetMetricStream XAmzTarget { get; init; }
}
