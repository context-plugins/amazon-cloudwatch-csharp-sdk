using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AccountPolicyApi;

/// <summary>
/// The inputs of the DescribeAccountPolicies operation.
/// </summary>
public sealed record DescribeAccountPoliciesOperationRequest
{
    public required XAmzTargetDescribeAccountPolicies XAmzTarget { get; init; }
}
