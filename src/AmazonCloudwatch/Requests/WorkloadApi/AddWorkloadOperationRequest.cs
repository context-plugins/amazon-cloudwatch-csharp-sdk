using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.WorkloadApi;

/// <summary>
/// The inputs of the AddWorkload operation.
/// </summary>
public sealed record AddWorkloadOperationRequest
{
    public required XAmzTargetAmazonCloudWatchWorkloadApi XAmzTarget { get; init; }
}
