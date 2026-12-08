using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricFilterApi;

/// <summary>
/// The inputs of the DeleteMetricFilter operation.
/// </summary>
public sealed record DeleteMetricFilterOperationRequest
{
    public required XAmzTargetAmazonCloudWatchMetricFilterApi XAmzTarget { get; init; }
}
