using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the UpdateCanary operation.
/// </summary>
public sealed record UpdateCanaryRequest
{
    /// <summary>
    /// The name of the canary that you want to update. To find the names of your canaries, use DescribeCanaries. You cannot change the name of a canary that has already been created.
    /// </summary>
    public required string Name { get; init; }

    public CanaryRequestUpdateCanary? Body { get; init; }
}
