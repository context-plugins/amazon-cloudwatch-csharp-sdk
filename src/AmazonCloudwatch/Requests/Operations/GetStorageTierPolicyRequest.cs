using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetStorageTierPolicy operation.
/// </summary>
public sealed record GetStorageTierPolicyRequest
{
    public required XAmzTargetGetStorageTierPolicy XAmzTarget { get; init; }
}
