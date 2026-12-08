using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the AssociateKmsKey operation.
/// </summary>
public sealed record AssociateKmsKeyOperationRequest
{
    public required XAmzTargetAssociateKmsKey XAmzTarget { get; init; }
}
