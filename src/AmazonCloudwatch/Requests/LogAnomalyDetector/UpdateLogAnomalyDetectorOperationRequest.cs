using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogAnomalyDetector;

/// <summary>
/// The inputs of the UpdateLogAnomalyDetector operation.
/// </summary>
public sealed record UpdateLogAnomalyDetectorOperationRequest
{
    public required XAmzTargetUpdateLogAnomalyDetector XAmzTarget { get; init; }
}
