namespace AmazonCloudwatch.Requests.Monitors;

/// <summary>
/// The inputs of the ListMonitors operation.
/// </summary>
public sealed record ListMonitorsRequest
{
    /// <summary>
    /// The token for the next set of results. You receive this token from a previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of monitor objects that you want to return with this call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The status of a monitor. This includes the status of the data processing for the monitor and the status of the monitor itself. For information about the statuses for a monitor, see Monitor.
    /// </summary>
    public string? MonitorStatus { get; init; }

    /// <summary>
    /// A boolean option that you can set to TRUE to include monitors for linked accounts in a list of monitors, when you've set up cross-account sharing in Amazon CloudWatch Internet Monitor. You configure cross-account sharing by using Amazon CloudWatch Observability Access Manager. For more information, see Internet Monitor cross-account observability in the Amazon CloudWatch Internet Monitor User Guide.
    /// </summary>
    public bool? IncludeLinkedAccounts { get; init; }
}
