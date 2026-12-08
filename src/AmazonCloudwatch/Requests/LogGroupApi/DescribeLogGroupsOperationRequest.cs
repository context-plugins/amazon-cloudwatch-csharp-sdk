using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the DescribeLogGroups operation.
/// </summary>
public sealed record DescribeLogGroupsOperationRequest
{
    public required XAmzTargetDescribeLogGroups XAmzTarget { get; init; }
}
