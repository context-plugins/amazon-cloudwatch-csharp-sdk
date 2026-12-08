using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogAnomalyDetector;

/// <summary>
/// The inputs of the ListLogAnomalyDetectors operation.
/// </summary>
public sealed record ListLogAnomalyDetectorsOperationRequest
{
    public required XAmzTargetListLogAnomalyDetectors XAmzTarget { get; init; }
}
