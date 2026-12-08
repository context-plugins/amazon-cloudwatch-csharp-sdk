using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogPatternApi;

/// <summary>
/// The inputs of the DescribeLogPattern operation.
/// </summary>
public sealed record DescribeLogPatternOperationRequest
{
    public required XAmzTargetDescribeLogPattern XAmzTarget { get; init; }
}
