using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Dashboards;

/// <summary>
/// The inputs of the GetDashboard operation.
/// </summary>
public sealed record GetDashboardRequest
{
    public required XAmzTargetGetDashboard XAmzTarget { get; init; }
}
