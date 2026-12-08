namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListHealthEvents operation.
/// </summary>
public sealed record ListHealthEventsRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The time when a health event started.
    /// </summary>
    public string? StartTime { get; init; }

    /// <summary>
    /// The time when a health event ended. If the health event is still ongoing, then the end time is not set.
    /// </summary>
    public string? EndTime { get; init; }

    /// <summary>
    /// The token for the next set of results. You receive this token from a previous call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of health event objects that you want to return with this call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The status of a health event.
    /// </summary>
    public string? EventStatus { get; init; }

    /// <summary>
    /// The account ID for an account that you've set up cross-account sharing for in Amazon CloudWatch Internet Monitor. You configure cross-account sharing by using Amazon CloudWatch Observability Access Manager. For more information, see Internet Monitor cross-account observability in the Amazon CloudWatch Internet Monitor User Guide.
    /// </summary>
    public string? LinkedAccountId { get; init; }
}
