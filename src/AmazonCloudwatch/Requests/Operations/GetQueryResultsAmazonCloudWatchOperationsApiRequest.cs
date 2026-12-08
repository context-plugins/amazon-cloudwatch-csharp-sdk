namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryResultsAmazonCloudWatchOperationsApi operation.
/// </summary>
public sealed record GetQueryResultsAmazonCloudWatchOperationsApiRequest
{
    /// <summary>
    /// The name of the monitor to return data for.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The ID of the query that you want to return data results for. A QueryId is an internally-generated identifier for a specific query.
    /// </summary>
    public required string QueryId { get; init; }

    /// <summary>
    /// The token for the next set of results. You receive this token from a previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of query results that you want to return with this call.
    /// </summary>
    public int? MaxResults { get; init; }
}
