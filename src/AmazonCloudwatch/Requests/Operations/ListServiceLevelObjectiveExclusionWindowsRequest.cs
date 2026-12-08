namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListServiceLevelObjectiveExclusionWindows operation.
/// </summary>
public sealed record ListServiceLevelObjectiveExclusionWindowsRequest
{
    /// <summary>
    /// The ID of the SLO to list exclusion windows for.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. If you omit this parameter, the default of 50 is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of service level objectives.
    /// </summary>
    public string? NextToken { get; init; }
}
