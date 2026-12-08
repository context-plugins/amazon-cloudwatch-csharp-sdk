using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the ListLogGroupsForQuery operation.
/// </summary>
public sealed record ListLogGroupsForQueryOperationRequest
{
    public required XAmzTargetListLogGroupsForQuery XAmzTarget { get; init; }
}
