namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the StopCanary operation.
/// </summary>
public sealed record StopCanaryRequest
{
    /// <summary>
    /// The name of the canary that you want to stop. To find the names of your canaries, use ListCanaries.
    /// </summary>
    public required string Name { get; init; }
}
