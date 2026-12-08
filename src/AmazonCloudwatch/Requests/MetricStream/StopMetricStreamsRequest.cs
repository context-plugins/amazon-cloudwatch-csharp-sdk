using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the StopMetricStreams operation.
/// </summary>
public sealed record StopMetricStreamsRequest
{
    public required XAmzTargetStopMetricStreams XAmzTarget { get; init; }
}
