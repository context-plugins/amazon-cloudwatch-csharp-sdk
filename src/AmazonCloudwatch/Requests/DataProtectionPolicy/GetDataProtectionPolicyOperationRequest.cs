using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DataProtectionPolicy;

/// <summary>
/// The inputs of the GetDataProtectionPolicy operation.
/// </summary>
public sealed record GetDataProtectionPolicyOperationRequest
{
    public required XAmzTargetGetDataProtectionPolicy XAmzTarget { get; init; }
}
