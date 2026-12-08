namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the DeleteAppMonitor operation.
/// </summary>
public sealed record DeleteAppMonitorRequest
{
    /// <summary>
    /// The name of the app monitor to delete.
    /// </summary>
    public required string Name { get; init; }
}
