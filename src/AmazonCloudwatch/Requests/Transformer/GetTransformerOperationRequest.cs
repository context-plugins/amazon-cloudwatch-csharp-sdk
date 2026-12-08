using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Transformer;

/// <summary>
/// The inputs of the GetTransformer operation.
/// </summary>
public sealed record GetTransformerOperationRequest
{
    public required XAmzTargetGetTransformer XAmzTarget { get; init; }
}
