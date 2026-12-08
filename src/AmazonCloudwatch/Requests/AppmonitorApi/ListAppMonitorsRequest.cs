namespace AmazonCloudwatch.Requests.AppmonitorApi;

/// <summary>
/// The inputs of the ListAppMonitors operation.
/// </summary>
public sealed record ListAppMonitorsRequest
{
    /// <summary>
    /// The maximum number of results to return in one operation. The default is 50. The maximum that you can specify is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use the token returned by the previous operation to request the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
