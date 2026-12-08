using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogPatternApi;

/// <summary>
/// The inputs of the ListLogPatterns operation.
/// </summary>
public sealed record ListLogPatternsOperationRequest
{
    public required XAmzTargetListLogPatterns XAmzTarget { get; init; }
}
