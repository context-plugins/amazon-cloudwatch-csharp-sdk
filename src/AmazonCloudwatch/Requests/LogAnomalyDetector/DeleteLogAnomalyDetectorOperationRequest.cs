using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogAnomalyDetector;

/// <summary>
/// The inputs of the DeleteLogAnomalyDetector operation.
/// </summary>
public sealed record DeleteLogAnomalyDetectorOperationRequest
{
    public required XAmzTargetDeleteLogAnomalyDetector XAmzTarget { get; init; }
}
