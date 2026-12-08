using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the ListMetricStreams operation.
/// </summary>
public sealed record ListMetricStreamsRequest
{
    public required XAmzTargetListMetricStreams XAmzTarget { get; init; }
}
