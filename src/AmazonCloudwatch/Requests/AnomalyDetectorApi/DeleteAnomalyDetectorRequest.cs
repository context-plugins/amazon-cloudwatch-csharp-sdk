using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AnomalyDetectorApi;

/// <summary>
/// The inputs of the DeleteAnomalyDetector operation.
/// </summary>
public sealed record DeleteAnomalyDetectorRequest
{
    public required XAmzTargetAmazonCloudWatchAnomalyDetectorApi XAmzTarget { get; init; }
}
