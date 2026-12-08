using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetService operation.
/// </summary>
public sealed record GetServiceRequest
{
    /// <summary>
    /// The start of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested start time will be rounded to the nearest hour.
    /// </summary>
    public required string StartTime { get; init; }

    /// <summary>
    /// The end of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested start time will be rounded to the nearest hour.
    /// </summary>
    public required string EndTime { get; init; }

    public ServiceRequest? Body { get; init; }
}
