using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFieldIndexes operation.
/// </summary>
public sealed record DescribeFieldIndexesOperationRequest
{
    public required XAmzTargetDescribeFieldIndexes XAmzTarget { get; init; }
}
