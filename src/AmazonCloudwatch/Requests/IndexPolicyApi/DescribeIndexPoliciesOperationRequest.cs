using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.IndexPolicyApi;

/// <summary>
/// The inputs of the DescribeIndexPolicies operation.
/// </summary>
public sealed record DescribeIndexPoliciesOperationRequest
{
    public required XAmzTargetDescribeIndexPolicies XAmzTarget { get; init; }
}
