using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLogObject operation.
/// </summary>
public sealed record GetLogObjectOperationRequest
{
    public required XAmzTargetGetLogObject XAmzTarget { get; init; }
}
