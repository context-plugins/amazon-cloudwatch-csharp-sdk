using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AccountPolicyApi;

/// <summary>
/// The inputs of the PutAccountPolicy operation.
/// </summary>
public sealed record PutAccountPolicyOperationRequest
{
    public required XAmzTargetPutAccountPolicy XAmzTarget { get; init; }
}
