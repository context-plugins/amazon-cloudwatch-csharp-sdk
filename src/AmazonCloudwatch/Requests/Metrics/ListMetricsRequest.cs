using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the ListMetrics operation.
/// </summary>
public sealed record ListMetricsRequest
{
    public required XAmzTargetAmazonCloudWatchMetricsApi XAmzTarget { get; init; }
}
