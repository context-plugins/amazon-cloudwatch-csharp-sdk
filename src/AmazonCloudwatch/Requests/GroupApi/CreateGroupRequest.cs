using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.GroupApi;

/// <summary>
/// The inputs of the CreateGroup operation.
/// </summary>
public sealed record CreateGroupRequest
{
    public GroupRequest? Body { get; init; }
}
