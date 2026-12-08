using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListGroups2 operation.
/// </summary>
public sealed record ListGroups2Request
{
    public GroupsRequest? Body { get; init; }
}
