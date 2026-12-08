namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the GetAppMonitor operation.
/// </summary>
public sealed record GetAppMonitorRequest
{
    /// <summary>
    /// The app monitor to retrieve information for.
    /// </summary>
    public required string Name { get; init; }
}
