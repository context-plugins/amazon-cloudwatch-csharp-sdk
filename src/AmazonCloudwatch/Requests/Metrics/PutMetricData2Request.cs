using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the PutMetricData2 operation.
/// </summary>
public sealed record PutMetricData2Request
{
    public required XAmzTargetPutMetricData XAmzTarget { get; init; }
}
