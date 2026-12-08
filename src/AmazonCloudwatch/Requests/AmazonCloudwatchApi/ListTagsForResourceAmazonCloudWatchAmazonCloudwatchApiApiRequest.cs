namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApi operation.
/// </summary>
public sealed record ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest
{
    /// <summary>
    /// The ARN of the canary or group that you want to view tags for. The ARN format of a canary is arn:aws:synthetics:Region:account-id:canary:canary-name . The ARN format of a group is arn:aws:synthetics:Region:account-id:group:group-name
    /// </summary>
    public required string ResourceArn { get; init; }
}
