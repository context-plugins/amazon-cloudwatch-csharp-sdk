using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the TagResourceAmazonCloudWatchAmazonCloudwatchApiApi operation.
/// </summary>
public sealed record TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest
{
    /// <summary>
    /// The ARN of the canary or group that you're adding tags to. The ARN format of a canary is arn:aws:synthetics:Region:account-id:canary:canary-name . The ARN format of a group is arn:aws:synthetics:Region:account-id:group:group-name
    /// </summary>
    public required string ResourceArn { get; init; }

    public TagsRequest? Body { get; init; }
}
