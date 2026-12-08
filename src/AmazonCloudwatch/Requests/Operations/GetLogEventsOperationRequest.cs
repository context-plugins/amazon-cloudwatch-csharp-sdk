using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetLogEvents operation.
/// </summary>
public sealed record GetLogEventsOperationRequest
{
    public required XAmzTargetGetLogEvents XAmzTarget { get; init; }
}
