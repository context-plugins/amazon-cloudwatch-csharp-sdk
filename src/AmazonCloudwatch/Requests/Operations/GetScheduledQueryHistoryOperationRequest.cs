using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetScheduledQueryHistory operation.
/// </summary>
public sealed record GetScheduledQueryHistoryOperationRequest
{
    public required XAmzTargetGetScheduledQueryHistory XAmzTarget { get; init; }
}
