using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListAssociatedGroups2 operation.
/// </summary>
public sealed record ListAssociatedGroups2Request
{
    /// <summary>
    /// The ARN of the canary that you want to view groups for.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ResourceGroupsRequest? Body { get; init; }
}
