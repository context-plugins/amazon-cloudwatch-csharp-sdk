using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the PutResourcePolicy2 operation.
/// </summary>
public sealed record PutResourcePolicy2Request
{
    public required XAmzTargetPutResourcePolicy XAmzTarget { get; init; }
}
