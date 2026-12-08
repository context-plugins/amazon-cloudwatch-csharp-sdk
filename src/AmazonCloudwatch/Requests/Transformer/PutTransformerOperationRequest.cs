using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Transformer;

/// <summary>
/// The inputs of the PutTransformer operation.
/// </summary>
public sealed record PutTransformerOperationRequest
{
    public required XAmzTargetPutTransformer XAmzTarget { get; init; }
}
