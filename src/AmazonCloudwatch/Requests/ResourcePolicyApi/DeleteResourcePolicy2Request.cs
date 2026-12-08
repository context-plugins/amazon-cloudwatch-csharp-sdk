using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the DeleteResourcePolicy2 operation.
/// </summary>
public sealed record DeleteResourcePolicy2Request
{
    public required XAmzTargetAmazonCloudWatchResourcePolicyApi XAmzTarget { get; init; }
}
