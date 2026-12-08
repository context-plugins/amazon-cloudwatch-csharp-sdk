using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeComponentConfiguration operation.
/// </summary>
public sealed record DescribeComponentConfigurationOperationRequest
{
    public required XAmzTargetDescribeComponentConfiguration XAmzTarget { get; init; }
}
