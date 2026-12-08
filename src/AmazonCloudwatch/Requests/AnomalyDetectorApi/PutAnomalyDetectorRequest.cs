using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AnomalyDetectorApi;

/// <summary>
/// The inputs of the PutAnomalyDetector operation.
/// </summary>
public sealed record PutAnomalyDetectorRequest
{
    public required XAmzTargetPutAnomalyDetector XAmzTarget { get; init; }
}
