using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Metricsdestination;

/// <summary>
/// The inputs of the PutRumMetricsDestination operation.
/// </summary>
public sealed record PutRumMetricsDestinationRequest
{
    /// <summary>
    /// The name of the CloudWatch RUM app monitor that will send the metrics.
    /// </summary>
    public required string AppMonitorName { get; init; }

    public RummetricsMetricsdestinationRequest? Body { get; init; }
}
