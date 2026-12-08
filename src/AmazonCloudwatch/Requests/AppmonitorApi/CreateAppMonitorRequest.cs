using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the CreateAppMonitor operation.
/// </summary>
public sealed record CreateAppMonitorRequest
{
    public AppmonitorRequest? Body { get; init; }
}
