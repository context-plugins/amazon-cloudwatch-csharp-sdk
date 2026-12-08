namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListServices operation.
/// </summary>
public sealed record ListServicesRequest
{
    /// <summary>
    /// The start of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested start time will be rounded to the nearest hour.
    /// </summary>
    public required string StartTime { get; init; }

    /// <summary>
    /// The end of the time period to retrieve information about. When used in a raw HTTP Query API, it is formatted as be epoch time in seconds. For example: 1698778057 Your requested start time will be rounded to the nearest hour.
    /// </summary>
    public required string EndTime { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. If you omit this parameter, the default of 50 is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of services.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If you are using this operation in a monitoring account, specify true to include services from source accounts in the returned data.
    /// </summary>
    public bool? IncludeLinkedAccounts { get; init; }

    /// <summary>
    /// Amazon Web Services Account ID.
    /// </summary>
    public string? AwsAccountId { get; init; }
}
