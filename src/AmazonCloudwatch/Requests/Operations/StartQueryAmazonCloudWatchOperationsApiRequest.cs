using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StartQueryAmazonCloudWatchOperationsApi operation.
/// </summary>
public sealed record StartQueryAmazonCloudWatchOperationsApiRequest
{
    /// <summary>
    /// The name of the monitor to query.
    /// </summary>
    public required string MonitorName { get; init; }

    public V20210603MonitorsQueriesRequest? Body { get; init; }
}
