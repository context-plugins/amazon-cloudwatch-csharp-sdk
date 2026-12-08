using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListLogPatternSets operation.
/// </summary>
public sealed record ListLogPatternSetsOperationRequest
{
    public required XAmzTargetListLogPatternSets XAmzTarget { get; init; }
}
