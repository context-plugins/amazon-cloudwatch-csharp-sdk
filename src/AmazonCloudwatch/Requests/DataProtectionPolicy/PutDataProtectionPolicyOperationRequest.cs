using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DataProtectionPolicy;

/// <summary>
/// The inputs of the PutDataProtectionPolicy operation.
/// </summary>
public sealed record PutDataProtectionPolicyOperationRequest
{
    public required XAmzTargetPutDataProtectionPolicy XAmzTarget { get; init; }
}
