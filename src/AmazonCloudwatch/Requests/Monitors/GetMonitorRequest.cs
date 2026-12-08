namespace AmazonCloudwatch.Requests.Monitors;

/// <summary>
/// The inputs of the GetMonitor operation.
/// </summary>
public sealed record GetMonitorRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The account ID for an account that you've set up cross-account sharing for in Amazon CloudWatch Internet Monitor. You configure cross-account sharing by using Amazon CloudWatch Observability Access Manager. For more information, see Internet Monitor cross-account observability in the Amazon CloudWatch Internet Monitor User Guide.
    /// </summary>
    public string? LinkedAccountId { get; init; }
}
