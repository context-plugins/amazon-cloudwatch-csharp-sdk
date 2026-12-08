using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Monitors;

/// <summary>
/// The inputs of the UpdateMonitor operation.
/// </summary>
public sealed record UpdateMonitorRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    public V20210603MonitorsRequestUpdateMonitor? Body { get; init; }
}
