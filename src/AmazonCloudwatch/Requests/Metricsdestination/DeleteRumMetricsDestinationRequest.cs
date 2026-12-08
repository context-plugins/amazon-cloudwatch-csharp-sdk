namespace AmazonCloudwatch.Requests.Metricsdestination;

/// <summary>
/// The inputs of the DeleteRumMetricsDestination operation.
/// </summary>
public sealed record DeleteRumMetricsDestinationRequest
{
    /// <summary>
    /// The name of the app monitor that is sending metrics to the destination that you want to delete.
    /// </summary>
    public required string AppMonitorName { get; init; }

    /// <summary>
    /// The type of destination to delete. Valid values are CloudWatch and Evidently.
    /// </summary>
    public required string Destination { get; init; }

    /// <summary>
    /// This parameter is required if Destination is Evidently. If Destination is CloudWatch, do not use this parameter. This parameter specifies the ARN of the Evidently experiment that corresponds to the destination to delete.
    /// </summary>
    public string? DestinationArn { get; init; }
}
