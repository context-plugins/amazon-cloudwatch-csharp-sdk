namespace AmazonCloudwatch.Requests.AmazonCloudwatchApi;

/// <summary>
/// The inputs of the ListTagsForResource1 operation.
/// </summary>
public sealed record ListTagsForResource1Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch resource that you want to view tags for. The ARN format of an Application Signals SLO is arn:aws:cloudwatch:Region:account-id:slo:slo-name For more information about ARN format, see Resource Types Defined by Amazon CloudWatch in the Amazon Web Services General Reference.
    /// </summary>
    public required string ResourceArn { get; init; }
}
