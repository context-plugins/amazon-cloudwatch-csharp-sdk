using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ScheduledQuery;

/// <summary>
/// The inputs of the CreateScheduledQuery operation.
/// </summary>
public sealed record CreateScheduledQueryOperationRequest
{
    public required XAmzTargetAmazonCloudWatchScheduledQueryApi XAmzTarget { get; init; }
}
