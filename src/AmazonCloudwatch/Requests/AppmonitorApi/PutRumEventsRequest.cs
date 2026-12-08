using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the PutRumEvents operation.
/// </summary>
public sealed record PutRumEventsRequest
{
    /// <summary>
    /// The ID of the app monitor that is sending this data.
    /// </summary>
    public required string Id { get; init; }

    public AppmonitorsRequest? Body { get; init; }
}
