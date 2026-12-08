using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourceMetricsConfigurationApi;

/// <summary>
/// The inputs of the UpdateResourceMetricsConfiguration operation.
/// </summary>
public sealed record UpdateResourceMetricsConfigurationRequest
{
    public required XAmzTargetUpdateResourceMetricsConfiguration XAmzTarget { get; init; }
}
