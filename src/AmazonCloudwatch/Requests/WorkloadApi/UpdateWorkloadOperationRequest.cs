using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.WorkloadApi;

/// <summary>
/// The inputs of the UpdateWorkload operation.
/// </summary>
public sealed record UpdateWorkloadOperationRequest
{
    public required XAmzTargetUpdateWorkload XAmzTarget { get; init; }
}
