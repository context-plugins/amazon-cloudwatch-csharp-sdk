namespace AmazonCloudwatch.Requests.Metricsdestination;

/// <summary>
/// The inputs of the ListRumMetricsDestinations operation.
/// </summary>
public sealed record ListRumMetricsDestinationsRequest
{
    /// <summary>
    /// The name of the app monitor associated with the destinations that you want to retrieve.
    /// </summary>
    public required string AppMonitorName { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. The default is 50. The maximum that you can specify is 100. To retrieve the remaining results, make another call with the returned NextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use the token returned by the previous operation to request the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
