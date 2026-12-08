using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteRetentionPolicy operation.
/// </summary>
public sealed record DeleteRetentionPolicyOperationRequest
{
    public required XAmzTargetDeleteRetentionPolicy XAmzTarget { get; init; }
}
