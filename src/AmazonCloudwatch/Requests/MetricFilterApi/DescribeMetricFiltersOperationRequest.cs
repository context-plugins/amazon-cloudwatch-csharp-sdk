using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.MetricFilterApi;

/// <summary>
/// The inputs of the DescribeMetricFilters operation.
/// </summary>
public sealed record DescribeMetricFiltersOperationRequest
{
    public required XAmzTargetDescribeMetricFilters XAmzTarget { get; init; }
}
