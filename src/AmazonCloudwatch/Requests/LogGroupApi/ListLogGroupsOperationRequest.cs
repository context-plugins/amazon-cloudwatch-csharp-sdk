using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the ListLogGroups operation.
/// </summary>
public sealed record ListLogGroupsOperationRequest
{
    public required XAmzTargetListLogGroups XAmzTarget { get; init; }
}
