using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.DataProtectionPolicy;

/// <summary>
/// The inputs of the DeleteDataProtectionPolicy operation.
/// </summary>
public sealed record DeleteDataProtectionPolicyOperationRequest
{
    public required XAmzTargetAmazonCloudWatchDataProtectionPolicyApi XAmzTarget { get; init; }
}
