using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutStorageTierPolicy operation.
/// </summary>
public sealed record PutStorageTierPolicyOperationRequest
{
    public required XAmzTargetPutStorageTierPolicy XAmzTarget { get; init; }
}
