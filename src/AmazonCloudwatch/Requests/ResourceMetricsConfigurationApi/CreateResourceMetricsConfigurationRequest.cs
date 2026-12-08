using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourceMetricsConfigurationApi;

/// <summary>
/// The inputs of the CreateResourceMetricsConfiguration operation.
/// </summary>
public sealed record CreateResourceMetricsConfigurationRequest
{
    public required XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi XAmzTarget { get; init; }
}
