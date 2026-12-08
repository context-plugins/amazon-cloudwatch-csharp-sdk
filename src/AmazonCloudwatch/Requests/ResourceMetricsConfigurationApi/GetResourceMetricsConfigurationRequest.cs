using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourceMetricsConfigurationApi;

/// <summary>
/// The inputs of the GetResourceMetricsConfiguration operation.
/// </summary>
public sealed record GetResourceMetricsConfigurationRequest
{
    public required XAmzTargetGetResourceMetricsConfiguration XAmzTarget { get; init; }
}
