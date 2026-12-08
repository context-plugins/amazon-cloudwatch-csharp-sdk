using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Transformer;

/// <summary>
/// The inputs of the TestTransformer operation.
/// </summary>
public sealed record TestTransformerOperationRequest
{
    public required XAmzTargetTestTransformer XAmzTarget { get; init; }
}
