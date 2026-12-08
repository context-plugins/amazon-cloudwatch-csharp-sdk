using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.IndexPolicyApi;

/// <summary>
/// The inputs of the PutIndexPolicy operation.
/// </summary>
public sealed record PutIndexPolicyOperationRequest
{
    public required XAmzTargetPutIndexPolicy XAmzTarget { get; init; }
}
