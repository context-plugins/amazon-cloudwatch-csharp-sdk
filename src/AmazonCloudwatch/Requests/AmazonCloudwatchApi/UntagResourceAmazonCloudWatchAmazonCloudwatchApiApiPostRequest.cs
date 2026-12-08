using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPost operation.
/// </summary>
public sealed record UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest
{
    public UntagResourceRequest? Body { get; init; }
}
