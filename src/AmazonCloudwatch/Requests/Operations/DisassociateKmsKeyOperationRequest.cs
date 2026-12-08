using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateKmsKey operation.
/// </summary>
public sealed record DisassociateKmsKeyOperationRequest
{
    public required XAmzTargetDisassociateKmsKey XAmzTarget { get; init; }
}
