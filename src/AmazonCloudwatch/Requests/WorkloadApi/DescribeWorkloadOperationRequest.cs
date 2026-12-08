using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.WorkloadApi;

/// <summary>
/// The inputs of the DescribeWorkload operation.
/// </summary>
public sealed record DescribeWorkloadOperationRequest
{
    public required XAmzTargetDescribeWorkload XAmzTarget { get; init; }
}
