using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourceMetricsConfigurationApi;

/// <summary>
/// The inputs of the DeleteResourceMetricsConfiguration operation.
/// </summary>
public sealed record DeleteResourceMetricsConfigurationRequest
{
    public required XAmzTargetDeleteResourceMetricsConfiguration XAmzTarget { get; init; }
}
