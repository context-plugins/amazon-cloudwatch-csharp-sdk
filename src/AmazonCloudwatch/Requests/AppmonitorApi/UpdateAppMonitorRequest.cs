using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the UpdateAppMonitor operation.
/// </summary>
public sealed record UpdateAppMonitorRequest
{
    /// <summary>
    /// The name of the app monitor to update.
    /// </summary>
    public required string Name { get; init; }

    public AppmonitorRequestUpdateAppMonitor? Body { get; init; }
}
