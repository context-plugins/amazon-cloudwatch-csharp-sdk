using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutRetentionPolicy operation.
/// </summary>
public sealed record PutRetentionPolicyOperationRequest
{
    public required XAmzTargetPutRetentionPolicy XAmzTarget { get; init; }
}
