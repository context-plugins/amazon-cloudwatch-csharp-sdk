using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the UntagLogGroup operation.
/// </summary>
public sealed record UntagLogGroupOperationRequest
{
    public required XAmzTargetUntagLogGroup XAmzTarget { get; init; }
}
