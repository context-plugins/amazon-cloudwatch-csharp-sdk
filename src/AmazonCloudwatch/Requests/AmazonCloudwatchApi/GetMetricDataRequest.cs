using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the GetMetricData operation.
/// </summary>
public sealed record GetMetricDataRequest
{
    public required XAmzTargetGetMetricData XAmzTarget { get; init; }
}
