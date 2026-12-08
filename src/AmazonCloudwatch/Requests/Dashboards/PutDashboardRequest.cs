using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Dashboards;

/// <summary>
/// The inputs of the PutDashboard operation.
/// </summary>
public sealed record PutDashboardRequest
{
    public required XAmzTargetPutDashboard XAmzTarget { get; init; }
}
