using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.GroupApi;

/// <summary>
/// The inputs of the ListAssociatedGroups operation.
/// </summary>
public sealed record ListAssociatedGroupsRequest
{
    /// <summary>
    /// The ARN of the canary that you want to view groups for.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ResourceGroupsRequest? Body { get; init; }
}
