using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ScheduledQuery;

/// <summary>
/// The inputs of the DeleteScheduledQuery operation.
/// </summary>
public sealed record DeleteScheduledQueryOperationRequest
{
    public required XAmzTargetDeleteScheduledQuery XAmzTarget { get; init; }
}
