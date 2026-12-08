using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the BatchCreateRumMetricDefinitions operation.
/// </summary>
public sealed record BatchCreateRumMetricDefinitionsRequest
{
    /// <summary>
    /// The name of the CloudWatch RUM app monitor that is to send the metrics.
    /// </summary>
    public required string AppMonitorName { get; init; }

    public RummetricsMetricsRequest? Body { get; init; }
}
