namespace AmazonCloudwatch.Requests.GroupApi;

/// <summary>
/// The inputs of the DeleteGroup operation.
/// </summary>
public sealed record DeleteGroupRequest
{
    /// <summary>
    /// Specifies which group to delete. You can specify the group name, the ARN, or the group ID as the GroupIdentifier.
    /// </summary>
    public required string GroupIdentifier { get; init; }
}
