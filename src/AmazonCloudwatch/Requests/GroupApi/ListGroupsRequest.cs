using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.GroupApi;

/// <summary>
/// The inputs of the ListGroups operation.
/// </summary>
public sealed record ListGroupsRequest
{
    public GroupsRequest? Body { get; init; }
}
