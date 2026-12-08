using System.Collections.Generic;

namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the BatchDeleteRumMetricDefinitions operation.
/// </summary>
public sealed record BatchDeleteRumMetricDefinitionsRequest
{
    /// <summary>
    /// The name of the CloudWatch RUM app monitor that is sending these metrics.
    /// </summary>
    public required string AppMonitorName { get; init; }

    /// <summary>
    /// Defines the destination where you want to stop sending the specified metrics. Valid values are CloudWatch and Evidently. If you specify Evidently, you must also specify the ARN of the CloudWatchEvidently experiment that is to be the destination and an IAM role that has permission to write to the experiment.
    /// </summary>
    public required string Destination { get; init; }

    /// <summary>
    /// An array of structures which define the metrics that you want to stop sending.
    /// </summary>
    public required IReadOnlyList<string> MetricDefinitionIds { get; init; }

    /// <summary>
    /// This parameter is required if Destination is Evidently. If Destination is CloudWatch, do not use this parameter. This parameter specifies the ARN of the Evidently experiment that was receiving the metrics that are being deleted.
    /// </summary>
    public string? DestinationArn { get; init; }
}
