using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the UpdateRumMetricDefinition operation.
/// </summary>
public sealed record UpdateRumMetricDefinitionRequest
{
    /// <summary>
    /// The name of the CloudWatch RUM app monitor that sends these metrics.
    /// </summary>
    public required string AppMonitorName { get; init; }

    public RummetricsMetricsRequestUpdateRumMetricDefinition? Body { get; init; }
}
