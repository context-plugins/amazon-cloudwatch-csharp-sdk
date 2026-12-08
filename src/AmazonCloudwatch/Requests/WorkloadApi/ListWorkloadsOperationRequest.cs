using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.WorkloadApi;

/// <summary>
/// The inputs of the ListWorkloads operation.
/// </summary>
public sealed record ListWorkloadsOperationRequest
{
    public required XAmzTargetListWorkloads XAmzTarget { get; init; }
}
