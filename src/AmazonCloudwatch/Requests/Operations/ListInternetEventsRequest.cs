namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListInternetEvents operation.
/// </summary>
public sealed record ListInternetEventsRequest
{
    /// <summary>
    /// The token for the next set of results. You receive this token from a previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of query results that you want to return with this call.
    /// </summary>
    public int? InternetEventMaxResults { get; init; }

    /// <summary>
    /// The start time of the time window that you want to get a list of internet events for.
    /// </summary>
    public string? StartTime { get; init; }

    /// <summary>
    /// The end time of the time window that you want to get a list of internet events for.
    /// </summary>
    public string? EndTime { get; init; }

    /// <summary>
    /// The status of an internet event.
    /// </summary>
    public string? EventStatus { get; init; }

    /// <summary>
    /// The type of network impairment.
    /// </summary>
    public string? EventType { get; init; }
}
