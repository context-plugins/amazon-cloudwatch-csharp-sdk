namespace AmazonCloudwatch.Requests.GroupApi;

/// <summary>
/// The inputs of the GetGroup operation.
/// </summary>
public sealed record GetGroupRequest
{
    /// <summary>
    /// Specifies the group to return information for. You can specify the group name, the ARN, or the group ID as the GroupIdentifier.
    /// </summary>
    public required string GroupIdentifier { get; init; }
}
