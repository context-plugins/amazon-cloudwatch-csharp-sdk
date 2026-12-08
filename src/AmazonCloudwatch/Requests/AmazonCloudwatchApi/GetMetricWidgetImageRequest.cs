using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the GetMetricWidgetImage operation.
/// </summary>
public sealed record GetMetricWidgetImageRequest
{
    public required XAmzTargetGetMetricWidgetImage XAmzTarget { get; init; }
}
