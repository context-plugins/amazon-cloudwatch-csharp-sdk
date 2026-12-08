using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Component;

/// <summary>
/// The inputs of the DescribeComponent operation.
/// </summary>
public sealed record DescribeComponentOperationRequest
{
    public required XAmzTargetDescribeComponent XAmzTarget { get; init; }
}
