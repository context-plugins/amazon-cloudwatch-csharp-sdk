namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StartCanary operation.
/// </summary>
public sealed record StartCanaryRequest
{
    /// <summary>
    /// The name of the canary that you want to run. To find canary names, use DescribeCanaries.
    /// </summary>
    public required string Name { get; init; }
}
