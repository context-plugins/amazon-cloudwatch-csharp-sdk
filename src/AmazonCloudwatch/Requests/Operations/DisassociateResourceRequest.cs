using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateResource operation.
/// </summary>
public sealed record DisassociateResourceRequest
{
    /// <summary>
    /// Specifies the group. You can specify the group name, the ARN, or the group ID as the GroupIdentifier.
    /// </summary>
    public required string GroupIdentifier { get; init; }

    public GroupDisassociateRequest? Body { get; init; }
}
