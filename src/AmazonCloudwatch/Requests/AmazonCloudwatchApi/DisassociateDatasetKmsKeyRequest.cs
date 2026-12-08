using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the DisassociateDatasetKmsKey operation.
/// </summary>
public sealed record DisassociateDatasetKmsKeyRequest
{
    public required XAmzTargetDisassociateDatasetKmsKey XAmzTarget { get; init; }
}
