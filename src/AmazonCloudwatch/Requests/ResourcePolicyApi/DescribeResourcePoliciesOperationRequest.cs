using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the DescribeResourcePolicies operation.
/// </summary>
public sealed record DescribeResourcePoliciesOperationRequest
{
    public required XAmzTargetDescribeResourcePolicies XAmzTarget { get; init; }
}
