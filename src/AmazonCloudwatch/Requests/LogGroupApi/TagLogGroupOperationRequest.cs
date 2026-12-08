using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the TagLogGroup operation.
/// </summary>
public sealed record TagLogGroupOperationRequest
{
    public required XAmzTargetTagLogGroup XAmzTarget { get; init; }
}
