using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListEntityEvents operation.
/// </summary>
public sealed record ListEntityEventsRequest
{
    /// <summary>
    /// The maximum number of change events to return in one operation. If you omit this parameter, the default of 50 is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of change events.
    /// </summary>
    public string? NextToken { get; init; }

    public EventsRequest? Body { get; init; }
}
