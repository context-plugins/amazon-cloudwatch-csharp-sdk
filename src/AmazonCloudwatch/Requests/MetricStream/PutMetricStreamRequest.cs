using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the PutMetricStream operation.
/// </summary>
public sealed record PutMetricStreamRequest
{
    public required XAmzTargetPutMetricStream XAmzTarget { get; init; }
}
