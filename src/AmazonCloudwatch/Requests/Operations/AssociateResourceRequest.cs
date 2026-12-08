using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the AssociateResource operation.
/// </summary>
public sealed record AssociateResourceRequest
{
    /// <summary>
    /// Specifies the group. You can specify the group name, the ARN, or the group ID as the GroupIdentifier.
    /// </summary>
    public required string GroupIdentifier { get; init; }

    public GroupAssociateRequest? Body { get; init; }
}
