using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.QueryDefinitionApi;

/// <summary>
/// The inputs of the DeleteQueryDefinition operation.
/// </summary>
public sealed record DeleteQueryDefinitionOperationRequest
{
    public required XAmzTargetAmazonCloudWatchQueryDefinitionApi XAmzTarget { get; init; }
}
