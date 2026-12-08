using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Query;

/// <summary>
/// The inputs of the StartQueryAmazonCloudWatchQueryApi operation.
/// </summary>
public sealed record StartQueryAmazonCloudWatchQueryApiRequest
{
    /// <summary>
    /// The name of the monitor to query.
    /// </summary>
    public required string MonitorName { get; init; }

    public V20210603MonitorsQueriesRequest? Body { get; init; }
}
