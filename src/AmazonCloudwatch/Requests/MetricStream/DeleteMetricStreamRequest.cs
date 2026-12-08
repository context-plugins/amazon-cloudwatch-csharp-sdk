using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricStream;

/// <summary>
/// The inputs of the DeleteMetricStream operation.
/// </summary>
public sealed record DeleteMetricStreamRequest
{
    public required XAmzTargetAmazonCloudWatchMetricStreamApi XAmzTarget { get; init; }
}
