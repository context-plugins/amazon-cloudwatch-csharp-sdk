using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.LogGroupApi;

/// <summary>
/// The inputs of the DeleteLogGroup operation.
/// </summary>
public sealed record DeleteLogGroupOperationRequest
{
    public required XAmzTargetDeleteLogGroup XAmzTarget { get; init; }
}
