using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Transformer;

/// <summary>
/// The inputs of the DeleteTransformer operation.
/// </summary>
public sealed record DeleteTransformerOperationRequest
{
    public required XAmzTargetAmazonCloudWatchTransformerApi XAmzTarget { get; init; }
}
