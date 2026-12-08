using System.Collections.Generic;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the UntagResourceAmazonCloudWatchAmazonCloudwatchApiApi operation.
/// </summary>
public sealed record UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest
{
    /// <summary>
    /// The ARN of the canary or group that you're removing tags from. The ARN format of a canary is arn:aws:synthetics:Region:account-id:canary:canary-name . The ARN format of a group is arn:aws:synthetics:Region:account-id:group:group-name
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The list of tag keys to remove from the resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
