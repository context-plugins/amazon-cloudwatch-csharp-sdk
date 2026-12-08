namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the DeleteCanary operation.
/// </summary>
public sealed record DeleteCanaryRequest
{
    /// <summary>
    /// The name of the canary that you want to delete. To find the names of your canaries, use DescribeCanaries.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Specifies whether to also delete the Lambda functions and layers used by this canary. The default is false. Your setting for this parameter is used only if the canary doesn't have AUTOMATIC for its ProvisionedResourceCleanup field. If that field is set to AUTOMATIC, then the Lambda functions and layers will be deleted when this canary is deleted. Type: Boolean
    /// </summary>
    public bool? DeleteLambda { get; init; }
}
