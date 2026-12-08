using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListGroupResources operation.
/// </summary>
public sealed record ListGroupResourcesRequest
{
    /// <summary>
    /// Specifies the group to return information for. You can specify the group name, the ARN, or the group ID as the GroupIdentifier.
    /// </summary>
    public required string GroupIdentifier { get; init; }

    public GroupResourcesRequest? Body { get; init; }
}
