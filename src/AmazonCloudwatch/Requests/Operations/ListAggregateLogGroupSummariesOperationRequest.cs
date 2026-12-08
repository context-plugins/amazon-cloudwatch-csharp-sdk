using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListAggregateLogGroupSummaries operation.
/// </summary>
public sealed record ListAggregateLogGroupSummariesOperationRequest
{
    public required XAmzTargetListAggregateLogGroupSummaries XAmzTarget { get; init; }
}
