namespace AmazonCloudwatch.Requests.Metrics;

/// <summary>
/// The inputs of the BatchGetRumMetricDefinitions operation.
/// </summary>
public sealed record BatchGetRumMetricDefinitionsRequest
{
    /// <summary>
    /// The name of the CloudWatch RUM app monitor that is sending the metrics.
    /// </summary>
    public required string AppMonitorName { get; init; }

    /// <summary>
    /// The type of destination that you want to view metrics for. Valid values are CloudWatch and Evidently.
    /// </summary>
    public required string Destination { get; init; }

    /// <summary>
    /// This parameter is required if Destination is Evidently. If Destination is CloudWatch, do not use this parameter. This parameter specifies the ARN of the Evidently experiment that corresponds to the destination.
    /// </summary>
    public string? DestinationArn { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. The default is 50. The maximum that you can specify is 100. To retrieve the remaining results, make another call with the returned NextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use the token returned by the previous operation to request the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
