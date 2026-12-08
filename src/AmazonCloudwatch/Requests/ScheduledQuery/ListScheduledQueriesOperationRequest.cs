using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ScheduledQuery;

/// <summary>
/// The inputs of the ListScheduledQueries operation.
/// </summary>
public sealed record ListScheduledQueriesOperationRequest
{
    public required XAmzTargetListScheduledQueries XAmzTarget { get; init; }
}
