using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.CanaryApi;

/// <summary>
/// The inputs of the CreateCanary operation.
/// </summary>
public sealed record CreateCanaryRequest
{
    public CanaryRequest? Body { get; init; }
}
