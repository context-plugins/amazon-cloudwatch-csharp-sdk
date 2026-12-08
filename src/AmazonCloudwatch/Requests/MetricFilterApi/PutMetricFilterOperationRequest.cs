using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricFilterApi;

/// <summary>
/// The inputs of the PutMetricFilter operation.
/// </summary>
public sealed record PutMetricFilterOperationRequest
{
    public required XAmzTargetPutMetricFilter XAmzTarget { get; init; }
}
