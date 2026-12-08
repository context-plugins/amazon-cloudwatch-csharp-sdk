using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.WorkloadApi;

/// <summary>
/// The inputs of the RemoveWorkload operation.
/// </summary>
public sealed record RemoveWorkloadOperationRequest
{
    public required XAmzTargetRemoveWorkload XAmzTarget { get; init; }
}
