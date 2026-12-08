using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutLogGroupDeletionProtection operation.
/// </summary>
public sealed record PutLogGroupDeletionProtectionOperationRequest
{
    public required XAmzTargetPutLogGroupDeletionProtection XAmzTarget { get; init; }
}
