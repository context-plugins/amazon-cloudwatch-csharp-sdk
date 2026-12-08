namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryStatus operation.
/// </summary>
public sealed record GetQueryStatusRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The ID of the query that you want to return the status for. A QueryId is an internally-generated dentifier for a specific query.
    /// </summary>
    public required string QueryId { get; init; }
}
