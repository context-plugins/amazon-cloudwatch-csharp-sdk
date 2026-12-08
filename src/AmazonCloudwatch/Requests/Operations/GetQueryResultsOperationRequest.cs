using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetQueryResults operation.
/// </summary>
public sealed record GetQueryResultsOperationRequest
{
    public required XAmzTargetGetQueryResults XAmzTarget { get; init; }
}
