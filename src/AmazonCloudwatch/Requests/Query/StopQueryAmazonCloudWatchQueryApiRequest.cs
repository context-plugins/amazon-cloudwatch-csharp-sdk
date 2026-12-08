namespace AmazonCloudwatch.Requests.Query;

/// <summary>
/// The inputs of the StopQueryAmazonCloudWatchQueryApi operation.
/// </summary>
public sealed record StopQueryAmazonCloudWatchQueryApiRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The ID of the query that you want to stop. A QueryId is an internally-generated identifier for a specific query.
    /// </summary>
    public required string QueryId { get; init; }
}
