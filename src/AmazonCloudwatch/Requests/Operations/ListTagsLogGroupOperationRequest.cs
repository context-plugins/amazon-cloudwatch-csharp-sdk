using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsLogGroup operation.
/// </summary>
public sealed record ListTagsLogGroupOperationRequest
{
    public required XAmzTargetListTagsLogGroup XAmzTarget { get; init; }
}
