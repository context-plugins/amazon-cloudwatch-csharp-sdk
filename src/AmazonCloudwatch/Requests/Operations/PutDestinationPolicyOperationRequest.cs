using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the PutDestinationPolicy operation.
/// </summary>
public sealed record PutDestinationPolicyOperationRequest
{
    public required XAmzTargetPutDestinationPolicy XAmzTarget { get; init; }
}
