using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.IndexPolicyApi;

/// <summary>
/// The inputs of the DeleteIndexPolicy operation.
/// </summary>
public sealed record DeleteIndexPolicyOperationRequest
{
    public required XAmzTargetAmazonCloudWatchIndexPolicyApi XAmzTarget { get; init; }
}
