using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the PutMetricData operation.
/// </summary>
public sealed record PutMetricDataRequest
{
    public required XAmzTargetPutMetricData XAmzTarget { get; init; }
}
