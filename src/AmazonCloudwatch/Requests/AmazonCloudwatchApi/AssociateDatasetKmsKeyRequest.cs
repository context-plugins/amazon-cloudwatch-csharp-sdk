using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the AssociateDatasetKmsKey operation.
/// </summary>
public sealed record AssociateDatasetKmsKeyRequest
{
    public required XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi XAmzTarget { get; init; }
}
