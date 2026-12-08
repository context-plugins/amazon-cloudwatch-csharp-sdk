using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AnomalyDetectorApi;

/// <summary>
/// The inputs of the DescribeAnomalyDetectors operation.
/// </summary>
public sealed record DescribeAnomalyDetectorsRequest
{
    public required XAmzTargetDescribeAnomalyDetectors XAmzTarget { get; init; }
}
