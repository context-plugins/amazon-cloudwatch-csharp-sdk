namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetHealthEvent operation.
/// </summary>
public sealed record GetHealthEventRequest
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    public required string MonitorName { get; init; }

    /// <summary>
    /// The internally-generated identifier of a health event. Because EventID contains the forward slash (“/”) character, you must URL-encode the EventID field in the request URL.
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// The account ID for an account that you've set up cross-account sharing for in Amazon CloudWatch Internet Monitor. You configure cross-account sharing by using Amazon CloudWatch Observability Access Manager. For more information, see Internet Monitor cross-account observability in the Amazon CloudWatch Internet Monitor User Guide.
    /// </summary>
    public string? LinkedAccountId { get; init; }
}
