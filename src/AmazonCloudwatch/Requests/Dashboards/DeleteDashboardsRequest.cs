using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Dashboards;

/// <summary>
/// The inputs of the DeleteDashboards operation.
/// </summary>
public sealed record DeleteDashboardsRequest
{
    public required XAmzTargetAmazonCloudWatchDashboardsApi XAmzTarget { get; init; }
}
