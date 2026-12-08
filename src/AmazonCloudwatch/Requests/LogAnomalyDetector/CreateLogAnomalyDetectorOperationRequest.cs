using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogAnomalyDetector;

/// <summary>
/// The inputs of the CreateLogAnomalyDetector operation.
/// </summary>
public sealed record CreateLogAnomalyDetectorOperationRequest
{
    public required XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi XAmzTarget { get; init; }
}
