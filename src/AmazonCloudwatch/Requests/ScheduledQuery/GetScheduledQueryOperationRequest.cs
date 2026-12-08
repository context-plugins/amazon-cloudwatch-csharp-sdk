using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ScheduledQuery;

/// <summary>
/// The inputs of the GetScheduledQuery operation.
/// </summary>
public sealed record GetScheduledQueryOperationRequest
{
    public required XAmzTargetGetScheduledQuery XAmzTarget { get; init; }
}
