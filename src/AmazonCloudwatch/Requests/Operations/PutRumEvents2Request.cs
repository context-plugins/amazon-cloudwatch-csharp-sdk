using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutRumEvents2 operation.
/// </summary>
public sealed record PutRumEvents2Request
{
    /// <summary>
    /// The ID of the app monitor that is sending this data.
    /// </summary>
    public required string Id { get; init; }

    public AppmonitorsRequest? Body { get; init; }
}
