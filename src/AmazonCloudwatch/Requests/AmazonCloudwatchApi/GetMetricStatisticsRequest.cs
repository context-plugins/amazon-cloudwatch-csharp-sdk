using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the GetMetricStatistics operation.
/// </summary>
public sealed record GetMetricStatisticsRequest
{
    public required XAmzTargetGetMetricStatistics XAmzTarget { get; init; }
}
