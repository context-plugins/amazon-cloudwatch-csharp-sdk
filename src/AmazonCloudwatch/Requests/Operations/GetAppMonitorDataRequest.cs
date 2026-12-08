using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetAppMonitorData operation.
/// </summary>
public sealed record GetAppMonitorDataRequest
{
    /// <summary>
    /// The name of the app monitor that collected the data that you want to retrieve.
    /// </summary>
    public required string Name { get; init; }

    public AppmonitorDataRequest? Body { get; init; }
}
