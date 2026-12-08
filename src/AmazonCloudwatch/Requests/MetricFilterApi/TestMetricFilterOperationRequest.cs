using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricFilterApi;

/// <summary>
/// The inputs of the TestMetricFilter operation.
/// </summary>
public sealed record TestMetricFilterOperationRequest
{
    public required XAmzTargetTestMetricFilter XAmzTarget { get; init; }
}
