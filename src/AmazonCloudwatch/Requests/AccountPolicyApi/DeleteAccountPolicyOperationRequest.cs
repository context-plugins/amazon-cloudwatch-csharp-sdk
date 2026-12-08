using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.AccountPolicyApi;

/// <summary>
/// The inputs of the DeleteAccountPolicy operation.
/// </summary>
public sealed record DeleteAccountPolicyOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
