namespace AmazonCloudwatch.Requests.Monitors;

/// <summary>
/// The inputs of the DeleteMonitor operation.
/// </summary>
public sealed record DeleteMonitorRequest
{
    /// <summary>
    /// The name of the monitor to delete.
    /// </summary>
    public required string MonitorName { get; init; }
}
