using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ScheduledQuery;

/// <summary>
/// The inputs of the UpdateScheduledQuery operation.
/// </summary>
public sealed record UpdateScheduledQueryOperationRequest
{
    public required XAmzTargetUpdateScheduledQuery XAmzTarget { get; init; }
}
