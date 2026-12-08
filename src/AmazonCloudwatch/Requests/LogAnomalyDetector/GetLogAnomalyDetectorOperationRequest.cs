using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogAnomalyDetector;

/// <summary>
/// The inputs of the GetLogAnomalyDetector operation.
/// </summary>
public sealed record GetLogAnomalyDetectorOperationRequest
{
    public required XAmzTargetGetLogAnomalyDetector XAmzTarget { get; init; }
}
