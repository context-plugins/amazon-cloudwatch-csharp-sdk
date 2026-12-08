using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.QueryDefinitionApi;

/// <summary>
/// The inputs of the DescribeQueryDefinitions operation.
/// </summary>
public sealed record DescribeQueryDefinitionsOperationRequest
{
    public required XAmzTargetDescribeQueryDefinitions XAmzTarget { get; init; }
}
