using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Dashboards;

/// <summary>
/// The inputs of the ListDashboards operation.
/// </summary>
public sealed record ListDashboardsRequest
{
    public required XAmzTargetListDashboards XAmzTarget { get; init; }
}
