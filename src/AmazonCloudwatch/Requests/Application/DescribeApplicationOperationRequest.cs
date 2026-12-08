using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Application;

/// <summary>
/// The inputs of the DescribeApplication operation.
/// </summary>
public sealed record DescribeApplicationOperationRequest
{
    public required XAmzTargetDescribeApplication XAmzTarget { get; init; }
}
