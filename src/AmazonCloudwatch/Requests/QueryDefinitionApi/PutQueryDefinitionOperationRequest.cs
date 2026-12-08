using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.QueryDefinitionApi;

/// <summary>
/// The inputs of the PutQueryDefinition operation.
/// </summary>
public sealed record PutQueryDefinitionOperationRequest
{
    public required XAmzTargetPutQueryDefinition XAmzTarget { get; init; }
}
