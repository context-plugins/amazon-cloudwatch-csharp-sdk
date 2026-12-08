using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Monitors;

/// <summary>
/// The inputs of the CreateMonitor operation.
/// </summary>
public sealed record CreateMonitorRequest
{
    public V20210603MonitorsRequest? Body { get; init; }
}
