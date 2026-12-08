using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the StartMetricStreams operation.
/// </summary>
public sealed record StartMetricStreamsRequest
{
    public required XAmzTargetStartMetricStreams XAmzTarget { get; init; }
}
