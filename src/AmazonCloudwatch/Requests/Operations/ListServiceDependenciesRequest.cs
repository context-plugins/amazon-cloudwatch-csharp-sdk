using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListServiceDependencies operation.
/// </summary>
public sealed record ListServiceDependenciesRequest
{
    /// <summary>
    /// The start of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested start time will be rounded to the nearest hour.
    /// </summary>
    public required string StartTime { get; init; }

    /// <summary>
    /// The end of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested end time will be rounded to the nearest hour.
    /// </summary>
    public required string EndTime { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. If you omit this parameter, the default of 50 is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of service dependencies.
    /// </summary>
    public string? NextToken { get; init; }

    public ServiceDependenciesRequest? Body { get; init; }
}
